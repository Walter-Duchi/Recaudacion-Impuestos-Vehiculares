using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;

namespace RecaudaciónImpuestosVehiculos.Controlador
{
    internal static class GeneradorPdf
    {
        private const string NombreImpresoraPdf = "Microsoft Print to PDF";

        public static bool GuardarTexto(string titulo, string contenido, string rutaDestino)
        {
            try
            {
                using (PrintDocument documento = new PrintDocument())
                {
                    if (!ConfigurarImpresora(documento, rutaDestino))
                    {
                        return false;
                    }

                    documento.PrintPage += (remitente, argumentos) =>
                    {
                        float margenIzquierdo = argumentos.MarginBounds.Left;
                        float margenSuperior = argumentos.MarginBounds.Top;
                        float anchoDisponible = argumentos.MarginBounds.Width;
                        float altoDisponible = argumentos.MarginBounds.Height;

                        using (Font fuenteTitulo = new Font("Arial", 16, FontStyle.Bold))
                        using (Font fuenteContenido = new Font("Arial", 11))
                        {
                            float posicionTitulo = margenSuperior;
                            argumentos.Graphics.DrawString(titulo, fuenteTitulo, Brushes.Black, margenIzquierdo, posicionTitulo);

                            float alturaTitulo = fuenteTitulo.GetHeight(argumentos.Graphics);
                            float posicionContenido = posicionTitulo + alturaTitulo + 10;
                            float alturaRestante = altoDisponible - (posicionContenido - margenSuperior);

                            RectangleF areaContenido = new RectangleF(margenIzquierdo, posicionContenido, anchoDisponible, alturaRestante);
                            argumentos.Graphics.DrawString(contenido, fuenteContenido, Brushes.Black, areaContenido);
                        }

                        argumentos.HasMorePages = false;
                    };

                    documento.Print();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool GuardarTabla(string titulo, IList<string> encabezados, IList<string[]> filas, string rutaDestino)
        {
            try
            {
                using (PrintDocument documento = new PrintDocument())
                {
                    if (!ConfigurarImpresora(documento, rutaDestino))
                    {
                        return false;
                    }

                    documento.DefaultPageSettings.Landscape = true;

                    int indiceFila = 0;
                    int totalColumnas = encabezados.Count;

                    using (Font fuenteTitulo = new Font("Arial", 14, FontStyle.Bold))
                    using (Font fuenteEncabezado = new Font("Arial", 10, FontStyle.Bold))
                    using (Font fuenteCelda = new Font("Arial", 9))
                    {
                        float[] anchosColumnas = null;

                        documento.PrintPage += (remitente, argumentos) =>
                        {
                            float margenIzquierdo = argumentos.MarginBounds.Left;
                            float margenSuperior = argumentos.MarginBounds.Top;
                            float anchoDisponible = argumentos.MarginBounds.Width;
                            float altoDisponible = argumentos.MarginBounds.Height;
                            float limiteInferior = margenSuperior + altoDisponible;

                            if (anchosColumnas == null)
                            {
                                anchosColumnas = CalcularAnchosColumnas(encabezados, filas, fuenteEncabezado, fuenteCelda, anchoDisponible);
                            }

                            float posicionY = margenSuperior;

                            if (indiceFila == 0)
                            {
                                argumentos.Graphics.DrawString(titulo, fuenteTitulo, Brushes.Black, margenIzquierdo, posicionY);
                                posicionY += fuenteTitulo.GetHeight(argumentos.Graphics) + 10;

                                float altoEncabezado = fuenteEncabezado.GetHeight(argumentos.Graphics) + 8;
                                float posicionX = margenIzquierdo;
                                for (int i = 0; i < totalColumnas; i++)
                                {
                                    RectangleF celdaEncabezado = new RectangleF(posicionX, posicionY, anchosColumnas[i], altoEncabezado);
                                    argumentos.Graphics.FillRectangle(Brushes.LightGray, celdaEncabezado);
                                    argumentos.Graphics.DrawRectangle(Pens.Black, celdaEncabezado.X, celdaEncabezado.Y, celdaEncabezado.Width, celdaEncabezado.Height);

                                    RectangleF areaTextoEncabezado = new RectangleF(celdaEncabezado.X + 3, celdaEncabezado.Y + 3, celdaEncabezado.Width - 6, celdaEncabezado.Height - 6);
                                    argumentos.Graphics.DrawString(encabezados[i], fuenteEncabezado, Brushes.Black, areaTextoEncabezado);

                                    posicionX += anchosColumnas[i];
                                }

                                posicionY += altoEncabezado;
                            }

                            while (indiceFila < filas.Count)
                            {
                                string[] fila = filas[indiceFila];
                                float altoFila = CalcularAltoFila(fila, anchosColumnas, fuenteCelda, argumentos.Graphics);

                                if (posicionY + altoFila > limiteInferior)
                                {
                                    argumentos.HasMorePages = true;
                                    return;
                                }

                                float posicionX = margenIzquierdo;
                                for (int i = 0; i < totalColumnas; i++)
                                {
                                    string texto = (i < fila.Length && fila[i] != null) ? fila[i] : string.Empty;
                                    RectangleF celda = new RectangleF(posicionX, posicionY, anchosColumnas[i], altoFila);
                                    argumentos.Graphics.DrawRectangle(Pens.Black, celda.X, celda.Y, celda.Width, celda.Height);

                                    RectangleF areaTexto = new RectangleF(celda.X + 3, celda.Y + 3, celda.Width - 6, celda.Height - 6);
                                    argumentos.Graphics.DrawString(texto, fuenteCelda, Brushes.Black, areaTexto);

                                    posicionX += anchosColumnas[i];
                                }

                                posicionY += altoFila;
                                indiceFila++;
                            }

                            argumentos.HasMorePages = false;
                        };

                        documento.Print();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool ImpresoraPdfDisponible()
        {
            foreach (string nombre in PrinterSettings.InstalledPrinters)
            {
                if (string.Equals(nombre, NombreImpresoraPdf, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static float[] CalcularAnchosColumnas(IList<string> encabezados, IList<string[]> filas, Font fuenteEncabezado, Font fuenteCelda, float anchoDisponible)
        {
            int totalColumnas = encabezados.Count;
            float[] anchosNaturales = new float[totalColumnas];
            const float anchoMinimo = 45f;

            using (Bitmap mapaBits = new Bitmap(1, 1))
            using (Graphics grafico = Graphics.FromImage(mapaBits))
            {
                for (int i = 0; i < totalColumnas; i++)
                {
                    float anchoMaximo = grafico.MeasureString(encabezados[i] ?? string.Empty, fuenteEncabezado).Width;

                    foreach (string[] fila in filas)
                    {
                        string texto = (i < fila.Length && fila[i] != null) ? fila[i] : string.Empty;
                        float ancho = grafico.MeasureString(texto, fuenteCelda).Width;
                        if (ancho > anchoMaximo)
                        {
                            anchoMaximo = ancho;
                        }
                    }

                    float anchoMaximoPermitido = anchoDisponible * 0.4f;
                    if (anchoMaximo + 8f > anchoMaximoPermitido)
                    {
                        anchoMaximo = anchoMaximoPermitido - 8f;
                    }

                    anchosNaturales[i] = Math.Max(anchoMaximo + 8f, anchoMinimo);
                }
            }

            float sumaAnchos = 0f;
            for (int i = 0; i < totalColumnas; i++)
            {
                sumaAnchos += anchosNaturales[i];
            }

            float[] anchosFinales = new float[totalColumnas];
            if (sumaAnchos > 0f)
            {
                float factor = anchoDisponible / sumaAnchos;
                for (int i = 0; i < totalColumnas; i++)
                {
                    anchosFinales[i] = anchosNaturales[i] * factor;
                }
            }

            return anchosFinales;
        }

        private static float CalcularAltoFila(string[] fila, float[] anchosColumnas, Font fuenteCelda, Graphics grafico)
        {
            float altoMaximo = 0f;

            for (int i = 0; i < anchosColumnas.Length; i++)
            {
                string texto = (i < fila.Length && fila[i] != null) ? fila[i] : string.Empty;
                float anchoDisponibleCelda = Math.Max(anchosColumnas[i] - 6f, 10f);
                SizeF tamano = grafico.MeasureString(texto, fuenteCelda, new SizeF(anchoDisponibleCelda, 10000f));

                if (tamano.Height > altoMaximo)
                {
                    altoMaximo = tamano.Height;
                }
            }

            return altoMaximo + 8f;
        }

        private static bool ConfigurarImpresora(PrintDocument documento, string rutaDestino)
        {
            if (!ImpresoraPdfDisponible())
            {
                return false;
            }

            documento.PrinterSettings.PrinterName = NombreImpresoraPdf;
            documento.PrinterSettings.PrintToFile = true;
            documento.PrinterSettings.PrintFileName = rutaDestino;
            documento.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            return true;
        }
    }
}
