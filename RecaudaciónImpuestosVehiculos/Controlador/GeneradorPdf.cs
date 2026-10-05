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

                    int indiceFila = 0;
                    int totalColumnas = encabezados.Count;

                    documento.PrintPage += (remitente, argumentos) =>
                    {
                        float margenIzquierdo = argumentos.MarginBounds.Left;
                        float margenSuperior = argumentos.MarginBounds.Top;
                        float anchoDisponible = argumentos.MarginBounds.Width;
                        float altoDisponible = argumentos.MarginBounds.Height;
                        float limiteInferior = margenSuperior + altoDisponible;

                        using (Font fuenteTitulo = new Font("Arial", 14, FontStyle.Bold))
                        using (Font fuenteEncabezado = new Font("Arial", 10, FontStyle.Bold))
                        using (Font fuenteCelda = new Font("Arial", 9))
                        {
                            float posicionY = margenSuperior;
                            float anchoColumna = anchoDisponible / totalColumnas;

                            if (indiceFila == 0)
                            {
                                argumentos.Graphics.DrawString(titulo, fuenteTitulo, Brushes.Black, margenIzquierdo, posicionY);
                                posicionY += fuenteTitulo.GetHeight(argumentos.Graphics) + 10;

                                float altoEncabezado = fuenteEncabezado.GetHeight(argumentos.Graphics) + 6;
                                for (int i = 0; i < totalColumnas; i++)
                                {
                                    RectangleF celdaEncabezado = new RectangleF(margenIzquierdo + (i * anchoColumna), posicionY, anchoColumna, altoEncabezado);
                                    argumentos.Graphics.FillRectangle(Brushes.LightGray, celdaEncabezado);
                                    argumentos.Graphics.DrawRectangle(Pens.Black, celdaEncabezado.X, celdaEncabezado.Y, celdaEncabezado.Width, celdaEncabezado.Height);
                                    argumentos.Graphics.DrawString(encabezados[i], fuenteEncabezado, Brushes.Black, celdaEncabezado);
                                }

                                posicionY += altoEncabezado;
                            }

                            float altoFila = fuenteCelda.GetHeight(argumentos.Graphics) + 6;

                            while (indiceFila < filas.Count)
                            {
                                if (posicionY + altoFila > limiteInferior)
                                {
                                    argumentos.HasMorePages = true;
                                    return;
                                }

                                string[] fila = filas[indiceFila];
                                for (int i = 0; i < totalColumnas; i++)
                                {
                                    string texto = (i < fila.Length && fila[i] != null) ? fila[i] : string.Empty;
                                    RectangleF celda = new RectangleF(margenIzquierdo + (i * anchoColumna), posicionY, anchoColumna, altoFila);
                                    argumentos.Graphics.DrawRectangle(Pens.Black, celda.X, celda.Y, celda.Width, celda.Height);
                                    argumentos.Graphics.DrawString(texto, fuenteCelda, Brushes.Black, celda);
                                }

                                posicionY += altoFila;
                                indiceFila++;
                            }

                            argumentos.HasMorePages = false;
                        }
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
