using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Utils;
using MySqlX.XDevAPI.Relational;
using System.Net.Sockets;
using System.Net;

namespace Softhouse.SigaMobile.Management
{
    public static class UtilUI
    {
        public static T Deserialize<T>(string json, bool ignoreRoot) where T : class 
        {
            try
            {
                return ignoreRoot
                    ? JObject.Parse(json)?.Properties()?.First()?.Value?.ToObject<T>()
                    : JObject.Parse(json)?.ToObject<T>();
            }
            catch
            {
                return JsonConvert.DeserializeObject<T>(json);
            }

        }
        public static List<T> GetCollections<T>(string urlApi, string requestUrl, string data)
        {
            List<T> model;
            try
            {
                using (var client = new HttpClient())
                {
                    var URL = $"{urlApi}{requestUrl}{data}";
                    var responseTask = client.GetAsync(URL);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        readTask.Wait();
                        var responseJson = readTask.Result;
                        model = Deserialize<List<T>>(responseJson, true);
                    }
                    else
                    {
                        model = default;
                    }
                }
            }
            catch (SocketException)
            {
                throw new Exception("Se produjo un error durante el intento de conexión." +
                     "\nEl host remoto no respondió adecuadamente tras un periodo de tiempo." +
                     "\nVerifique que la IP pública esté correctamente ingresada." +
                     "\n\nSi el problema persiste contáctese con el administrador.");
            }
            catch (WebException)
            {
                throw new Exception("Se produjo un error durante el intento de conexión." +
                     "\nEl host remoto no respondió adecuadamente tras un periodo de tiempo." +
                     "\nVerifique que la IP pública esté correctamente ingresada." +
                     "\n\nSi el problema persiste contáctese con el administrador.");
            }
            catch (HttpRequestException)
            {
                throw new Exception("Se produjo un error durante el intento de conexión." +
                     "\nEl host remoto no respondió adecuadamente tras un periodo de tiempo." +
                     "\nVerifique que la IP pública esté correctamente ingresada." +
                     "\n\nSi el problema persiste contáctese con el administrador.");
            }
            catch (Exception ex) when (ex.InnerException is HttpRequestException)
            {
                throw new Exception("Se produjo un error durante el intento de conexión." +
                     "\nEl host remoto no respondió adecuadamente tras un periodo de tiempo." +
                     "\nVerifique que la IP pública esté correctamente ingresada." +
                     "\n\nSi el problema persiste contáctese con el administrador.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inesperado: {ex.Message}");
            }

            return model;
        }
        public static async Task<List<T>> GetCollectionsAsync<T>(string urlApi, string requestUrl, string data)
        {
            try
            {
                using (var client = new HttpClient()) // Cambiamos `using var` por la forma tradicional
                {
                    var url = $"{urlApi}{requestUrl}{data}";
                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        return default;

                    var responseJson = await response.Content.ReadAsStringAsync();
                    return Deserialize<List<T>>(responseJson, true);
                }
            }
            catch (HttpRequestException)
            {
                throw new Exception("Error de conexión: el host remoto no respondió adecuadamente.\n" +
                                    "Verifique la IP pública.\nSi el problema persiste, contacte al administrador.");
            }
            catch (Exception ex) when (ex.InnerException is HttpRequestException)
            {
                throw new Exception("Error de conexión: el host remoto no respondió adecuadamente.\n" +
                                    "Verifique la IP pública.\nSi el problema persiste, contacte al administrador.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inesperado: {ex.Message}");
            }
        }

        public static List<T> GetAsyncApi<T>(string uRL)
        {
            using (HttpClient client = new HttpClient())
            {
                var cliresponse = client.GetAsync(uRL);
                cliresponse.Wait();
                var result = cliresponse.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    readTask.Wait();
                    var responseJson = readTask.Result;
                    var lstObject = JsonConvert.DeserializeObject<List<T>>(responseJson);

                    return lstObject;
                }
                else return new List<T>();
            }
        }
        public static string ReplaceCharacter(string texto)
        {
            //texto = texto.Replace("\"", "\\\"");
            texto = texto.Replace("'", " ");
            texto = texto.Replace("\"", " u0022");
            texto = texto.Replace("\\", " u005C");
            texto = texto.Replace("/", " u002F");
            texto = texto.Replace("*", " u002A");
            return texto;
        }
        public static bool IsNumeric(string text) => double.TryParse(text, out _);
        public static string UnicodeToString(string strUnicode)
        {
            strUnicode = strUnicode.Replace(" u0022", "\u0022");
            strUnicode = strUnicode.Replace(" u002F", "\u002F");
            strUnicode = strUnicode.Replace(" u002A", "\u002A");
            strUnicode = strUnicode.Replace(" u005C", "\u005C");
            return Encoding.UTF8.GetString(Encoding.Convert(Encoding.Unicode, Encoding.UTF8, Encoding.Unicode.GetBytes(strUnicode)));
        }
        public static DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }
        public static void DataExport<T>(ExcelWorksheet Sheet, Type temp, IList<T> list, string[] exclCol = null, string[] requestCol = null)
        {
            var dt = ConvertToDataTable(list);
            int idx = 0;
            string[] alpha = {"A","B","C","D","E","F", "G","H", "I","J", "K","L", "M","N", "O","P", "Q","R", "S","T", "U","V", "W","X", "Y","Z"
                            , "AA","AB","AC","AD","AE","AF", "AG","AH", "AI","AJ", "AK","AL", "AM","AN", "AO","AP", "AQ","AR", "AS","AT", "AU"
                            , "AV", "AW","AX", "AY","AZ" };
            string cellName;

            foreach (PropertyInfo pro in temp.GetProperties().ToList())
            {
                if (exclCol != null && exclCol.Contains(pro.Name.ToUpper()))
                    continue;

                if (requestCol != null && !requestCol.Contains(pro.Name.ToUpper()))
                    continue;

                DisplayAttribute[] array = (DisplayAttribute[])pro.GetCustomAttributes(typeof(DisplayAttribute), inherit: false);
                cellName = alpha[idx] + "2";
                Sheet.Cells[cellName].Value = ((array.Length != 0) ? array[0].Name : pro.Name);
                idx = idx + 1;

            }
            cellName = "A2:" + alpha[idx-1] + "2";

            Sheet.Cells[cellName].Style.Border.Left.Style = ExcelBorderStyle.Thin;
            Sheet.Cells[cellName].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            Sheet.Cells[cellName].Style.Border.Right.Style = ExcelBorderStyle.Thin;
            Sheet.Cells[cellName].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            Sheet.Cells[cellName].Style.Font.Bold = true;

            Color colFromHex = ColorTranslator.FromHtml("#00b388");
            Sheet.Cells[cellName].Style.Fill.PatternType = ExcelFillStyle.Solid;
            Sheet.Cells[cellName].Style.Fill.BackgroundColor.SetColor(colFromHex);
            Sheet.Cells[cellName].Style.Font.Color.SetColor(Color.White);


            int counter = 3;
            idx = 0;
            foreach (DataRow dr in dt.Rows)
            {
                idx = 0;

                foreach (DataColumn column in dr.Table.Columns)
                {
                    foreach (PropertyInfo pro in temp.GetProperties().ToList())
                    {
                        if (exclCol != null && exclCol.Contains(pro.Name.ToUpper()))
                            continue;

                        if (requestCol != null && !requestCol.Contains(pro.Name.ToUpper()))
                            continue;

                        if (pro.Name.ToUpper() == column.ColumnName.ToUpper())
                        {
                            cellName = alpha[idx] + counter;
                            if (pro.PropertyType.FullName == "System.String")
                            {
                                Sheet.Cells[cellName].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                if (!string.IsNullOrEmpty(Convert.ToString(dr[column.ColumnName])) 
                                    && (Convert.ToString(dr[column.ColumnName]).StartsWith("$")
                                    || Convert.ToString(dr[column.ColumnName]).EndsWith("%"))
                                    || IsNumeric(Convert.ToString(dr[column.ColumnName])))
                                    Sheet.Cells[cellName].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;


                            }
                            if (pro.PropertyType.FullName == "System.Int32"
                                || pro.PropertyType.FullName == "System.Double"
                                || pro.PropertyType.FullName == "System.Decimal"
                                || pro.PropertyType.FullName.Contains("System.DateTime"))
                            {
                                Sheet.Cells[cellName].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            }

                            if (pro.PropertyType.FullName.Contains("System.DateTime"))
                            {
                                if (dr[column.ColumnName] != DBNull.Value)
                                {
                                    Sheet.Cells[cellName].Value = Convert.ToDateTime(dr[column.ColumnName]).ToString("dd/MM/yyyy");
                                }

                            }
                            else if (pro.PropertyType.FullName == "System.Boolean")
                            {
                                if (dr[column.ColumnName] != DBNull.Value)
                                {
                                    Sheet.Cells[cellName].Value = Convert.ToBoolean(dr[column.ColumnName]) ? "SI" : "NO";
                                }
                                else { Sheet.Cells[cellName].Value = "NO"; }
                                Sheet.Cells[cellName].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            }
                            else
                            {
                                Sheet.Cells[cellName].Value = dr[column.ColumnName] ?? DBNull.Value;
                            }
                            idx = idx + 1;

                        }
                    }
                }
                counter = counter + 1;
            }

            cellName = "A:" + alpha[idx];
            Sheet.Cells[cellName].AutoFitColumns();

            string fileRootPath = "https://soft-house.com.ar/";
            var displayText = "© " + DateTime.Now.ToString("yyyy") + " - S.I.G.A. Mobile 2.0 - Powered By SoftHouse";
            Sheet.Cells[string.Format(alpha[idx-4] + "{0}:" + alpha[idx-1] + "{0}", counter + 8)].Formula = "HYPERLINK(\"" + fileRootPath + "\",\"" + displayText + "\")";
            Sheet.Cells[string.Format(alpha[idx - 4] + "{0}:" + alpha[idx - 1] + "{0}", counter + 8)].Merge = true;

        }
        public static bool VisitCurrentDay(string strDiasVisita, DateTime? day = null)
        {
            if (string.IsNullOrEmpty(strDiasVisita) || strDiasVisita.Length != 7)
                return false;

            var pCultureInfoName = "es-AR";
            System.Globalization.CultureInfo myInfo = new System.Globalization.CultureInfo(pCultureInfoName);

            var hoy = DateTime.Now.ToString("ddd", myInfo).ToLower().Replace(".", "");

            if(day.HasValue && day.Value != DateTime.MinValue)
                hoy = day.Value.ToString("ddd", myInfo).ToLower().Replace(".", "");

            var diasSemana = new[] { "dom", "lun", "mar", "mié", "jue", "vie", "sáb" };

            var posicionDia = Array.IndexOf(diasSemana, hoy);
            if (posicionDia == -1)
                return false;

            return strDiasVisita[posicionDia] == '1';
        }
    }
}