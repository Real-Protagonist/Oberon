using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;
using PharmStore;
using System.Data.SqlClient;

namespace School2
{
    class Funcoes
    {
        private int verify;
        //public static String mes;

        private void material(MaterialSkin.Controls.MaterialForm mf)
        {
            MaterialSkin.MaterialSkinManager ms = MaterialSkin.MaterialSkinManager.Instance;
            ms.AddFormToManage(mf);
            ms.Theme = MaterialSkin.MaterialSkinManager.Themes.DARK;
            ms.ColorScheme = new MaterialSkin.ColorScheme(MaterialSkin.Primary.BlueGrey400, MaterialSkin.Primary.BlueGrey900, MaterialSkin.Primary.Blue900, MaterialSkin.Accent.Amber400, MaterialSkin.TextShade.BLACK);
        }

        public bool valida(String campo)
        {
            if (String.IsNullOrEmpty(campo))
                return true;
            else
                return false;
        }

        public bool validaStr(String campo)
        {
            if (campo == "")
                return true;
            else
                return false;
        }

        public bool validaInt(String campo)
        {
            int valor;
            if (int.TryParse(campo, out valor))
                return true;
            else
                return false;
        }

        public bool validaFloat(String valor)
        {
            double valorN;
            if (double.TryParse(valor, out valorN))
                return true;
            else
                return false;
        }

        public bool tamanho(String txt)
        {
            if (txt.Length == 9)
                return true;
            else
                return false;
        }

        //Validar contactos
        public bool numero(String numero)
        {
            if (int.Parse(numero.Substring(0, 2)) != 99 && int.Parse(numero.Substring(0, 2)) != 92 && int.Parse(numero.Substring(0, 2)) != 93 && int.Parse(numero.Substring(0, 2)) != 94)
                return false;
            else
                return true;
        }

        //public static bool IsValidEmail(String email)
        //{
        //    try
        //    {
        //        email = Regex.Replace(email, @"(@)(.+)$", DomainMapper, RegexOptions.None, TimeSpan.FromMilliseconds);
        //        string DomainMapper(Match match)
        //        {
        //            var idn = new IdnMapping();
        //            var domainName = idn.GetAscii(match.Group[2].Value);
        //            return match.Group[1].Value + domainName;
        //        }
        //    }
        //    catch (RegexMatchTimeoutException e)
        //    {
        //        return false;
        //    }
        //    catch (ArgumentException e)
        //    {
        //        return false;
        //    }

        //    try
        //    {
        //        return Regex.IsMatch(emial, @"^(?("") ("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\@"(?(\[)(\[(\d{ 1,3}\.){ 3}\d{ 1,3}\])| (([0 - 9a - z][-0 - 9a - z] *[0 - RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
        //    }
        //    catch (RegexMatchTimeoutException e)
        //    {
        //        return false;
        //    }
        //}

        public int getVerify()
        {
            return this.verify;
        }

        public void setVerify(int n)
        {
            this.verify = n;
        }

        public static string EscreverExtenso(decimal valor)
        {
            string strValor = valor.ToString("000000000000000.00");
            string valor_por_extenso = string.Empty;

            for (int i = 0; i <= 15; i += 3)
            {
                valor_por_extenso += Escrever_Valor_Extenso(Convert.ToDecimal(strValor.Substring(i, 3)));
                if (i == 0 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(0, 3)) == 1)
                        valor_por_extenso += "Trilhão " + ((Convert.ToDecimal(strValor.Substring(3,12)) > 0) ?"E ":string.Empty);
                    else if(Convert.ToInt32(strValor.Substring(0,3)) > 1)
                        valor_por_extenso += "Trilhões " + ((Convert.ToDecimal(strValor.Substring(3,12)) > 0) ?"E ":string.Empty);
                }
                else if (i == 3 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(3,3)) == 1)
                        valor_por_extenso += "Bilhão " + ((Convert.ToDecimal(strValor.Substring(6,9)) > 0) ?"E ":string.Empty);
                    else
                        valor_por_extenso += "Bilhões " + ((Convert.ToDecimal(strValor.Substring(6,9)) > 0) ?"E ":string.Empty);
                }
                else if (i == 6 & valor_por_extenso != string.Empty)
                {
                    if (Convert.ToInt32(strValor.Substring(6,3)) == 1)
                        valor_por_extenso += "Milhão " + ((Convert.ToDecimal(strValor.Substring(9,6)) > 0) ?"E ":string.Empty);
                    else
                        valor_por_extenso += "Milhões " + ((Convert.ToDecimal(strValor.Substring(9,6)) > 0) ?"E ":string.Empty);
                }
                else if (i == 9 & valor_por_extenso != string.Empty)
                    if (Convert.ToInt32(strValor.Substring(9,3)) > 0)
                        valor_por_extenso += "Mil " + ((Convert.ToDecimal(strValor.Substring(12,3)) > 0) ?"E ":string.Empty);

                if (i == 12)
                {
                    if (valor_por_extenso.Length > 8)
                        if (valor_por_extenso.Substring(valor_por_extenso.Length - 6, 6) == "Bilhão" | valor_por_extenso.Substring(valor_por_extenso.Length - 6, 6) == "Milhão")
                            valor_por_extenso += "De ";
                        else
                            if (valor_por_extenso.Substring(valor_por_extenso.Length - 7, 7) == "Bilhões" | valor_por_extenso.Substring(valor_por_extenso.Length - 7, 7) == "Milhões" | valor_por_extenso.Substring(valor_por_extenso.Length - 8, 7) == "Trilhões")
                                valor_por_extenso += "De ";
                            else
                                if (valor_por_extenso.Substring(valor_por_extenso.Length - 8, 8) == "Trilhões")
                                    valor_por_extenso += "De ";
                        if (Convert.ToInt64(strValor.Substring(0, 15)) == 1)
                            valor_por_extenso += "Kwanza";
                        else if (Convert.ToInt64(strValor.Substring(0, 15)) > 1)
                            valor_por_extenso += "Kwanzas";

                        if (Convert.ToInt32(strValor.Substring(16, 2)) > 0 && valor_por_extenso != string.Empty)
                            valor_por_extenso += "E ";

                    if (i == 15)
                        if (Convert.ToInt32(strValor.Substring(16, 2)) == 1)
                            valor_por_extenso += "Centavo";
                        else
                            valor_por_extenso += "Centavos";
                }
            }
            return valor_por_extenso;
        }

        static string Escrever_Valor_Extenso(decimal valor)
        {
            if (valor <= 0)
                return string.Empty;
            else
            {
                string montagem = string.Empty;
                if (valor > 0 & valor < 1)
                    valor *= 100;

                string strValor = valor.ToString("000");
                int a = Convert.ToInt32(strValor.Substring(0,1));
                int b = Convert.ToInt32(strValor.Substring(1,1));
                int c = Convert.ToInt32(strValor.Substring(2,1));

                if (a == 1) montagem += (b + c == 0) ? "Cem " : "Cento ";
                else if (a == 2) montagem += "Duzentos ";
                else if (a == 3) montagem += "Trezentos ";
                else if (a == 4) montagem += "Quatrocentos ";
                else if (a == 5) montagem += "Quinhetos ";
                else if (a == 6) montagem += "Seiscentos ";
                else if (a == 7) montagem += "Setecentos ";
                else if (a == 8) montagem += "Oitocentos ";
                else if (a == 9) montagem += "Novecentos ";

                if (b == 1)
                {
                    if (c == 0) montagem += ((a > 0) ? "E " : string.Empty) + "Dez ";
                    else if (c == 1) montagem += ((a > 0) ? "E " : string.Empty) + "Onze ";
                    else if (c == 2) montagem += ((a > 0) ? "E " : string.Empty) + "Doze ";
                    else if (c == 3) montagem += ((a > 0) ? "E " : string.Empty) + "Trez ";
                    else if (c == 4) montagem += ((a > 0) ? "E " : string.Empty) + "Catorze ";
                    else if (c == 5) montagem += ((a > 0) ? "E " : string.Empty) + "Quinze ";
                    else if (c == 6) montagem += ((a > 0) ? "E " : string.Empty) + "Dezesseis ";
                    else if (c == 7) montagem += ((a > 0) ? "E " : string.Empty) + "Dezessete ";
                    else if (c == 8) montagem += ((a > 0) ? "E " : string.Empty) + "Dezoito ";
                    else if (c == 9) montagem += ((a > 0) ? "E " : string.Empty) + "Dezenove ";
                }
                else if (b == 2) montagem += ((a > 0) ? "E " : string.Empty) + "Vinte ";
                else if (b == 3) montagem += ((a > 0) ? "E " : string.Empty) + "Trinta ";
                else if (b == 4) montagem += ((a > 0) ? "E " : string.Empty) + "Quarenta ";
                else if (b == 5) montagem += ((a > 0) ? "E " : string.Empty) + "Cinquenta ";
                else if (b == 6) montagem += ((a > 0) ? "E " : string.Empty) + "Sessenta ";
                else if (b == 7) montagem += ((a > 0) ? "E " : string.Empty) + "Setenta ";
                else if (b == 8) montagem += ((a > 0) ? "E " : string.Empty) + "Oitenta ";
                else if (b == 9) montagem += ((a > 0) ? "E " : string.Empty) + "Noventa ";

                if (strValor.Substring(1, 1) != "1" & c != 0 & montagem != string.Empty) montagem += "E ";

                if (strValor.Substring(1, 1) != "1")
                    if (c == 1) montagem += "Um ";
                    else if (c == 2) montagem += "Dois ";
                    else if (c == 3) montagem += "Três ";
                    else if (c == 4) montagem += "Quatro ";
                    else if (c == 5) montagem += "Cinco ";
                    else if (c == 6) montagem += "Seis ";
                    else if (c == 7) montagem += "Sete ";
                    else if (c == 8) montagem += "Oito ";
                    else if (c == 9) montagem += "Nove ";

                return montagem;
            }
        }

        public int exp()
        {
            int n = 0;
            Connect cn = new Connect();
            cn.connect().Open();
            SqlCommand cm = new SqlCommand("SELECT COUNT(ID) as idn FROM Produtos WHERE Data_Vencimento <= '" + DateTime.Now.ToString("yyyy-MM-dd") + "'", cn.connect());
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                if (int.Parse(dr["idn"].ToString()) > 0)
                    n =  int.Parse(dr["idn"].ToString());
            dr.Close();
            return n;
        }
    }
}
