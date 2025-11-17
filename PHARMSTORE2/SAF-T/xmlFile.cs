using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using PharmStore;
using System.Xml;
using IMPAL;
using System.Globalization;

namespace PHARMSTORE2.SAF_T
{
    class xmlFile
    {

        Connect cn = new Connect();
        NumberFormatInfo nbf = new CultureInfo("en-US").NumberFormat;
        CultureInfo df = new CultureInfo("pt-PT");
        public void saveXML(String dti, String dtf)
        {
            df.NumberFormat.NumberDecimalSeparator = ".";
            df.NumberFormat.NumberGroupSeparator = "";
            //int n = 0;
            cn.connect().Open();
            SqlCommand cm;
            //= new SqlCommand("SELECT ", cn.connect());
            SqlDataReader dr;
            //= cm.ExecuteReader();
            //if (dr.Read())
            //    if (!String.IsNullOrEmpty(dr["pdi"].ToString()))
            //        n = int.Parse(dr["pdi"].ToString());
            //dr.Close();

            //if (n != 0)
            //{
            //    cm = new SqlCommand("SELECT * FROM ", cn.connect());
            //}

            String dtii = (DateTime.Parse(dti).Year +""+DateTime.Parse(dti).Month+""+DateTime.Parse(dti).Day).ToString();
            String dtff = (DateTime.Parse(dtf).Year + "" + DateTime.Parse(dtf).Month + "" + DateTime.Parse(dtf).Day).ToString();

            UTF8Encoding ut = new UTF8Encoding();
            XmlTextWriter xml = new XmlTextWriter("C:\\saft_file\\Saft" + dtii +"_" + dtff + ".xml", ut);
            xml.WriteStartDocument();
            xml.WriteStartElement("AuditFile", "urn:OECD:StandardAuditFile-Tax:AO_1.01_01");
            xml.WriteStartAttribute("xmlns:xsi");
            xml.WriteString("http://www.w3.org/2001/XMLSchema-instance");
            xml.WriteEndAttribute();

            //CABECALHO
            xml.WriteStartElement("Header");
            xml.WriteStartElement("AuditFileVersion");
            xml.WriteString("1.01_01");
            xml.WriteEndElement();

            String nif = "", crB = "", nome = "", cidade = "", brr = "", str = "", cs = "";
            xml.WriteStartElement("CompanyID");
            cm = new SqlCommand("SELECT * FROM Empresa", cn.connect());
            dr = cm.ExecuteReader();
            if (dr.Read())
            {
                xml.WriteString(dr["Registo_Comercial"].ToString());
                nif = dr["NIF"].ToString();
                crB = dr["Actividade_Principal"].ToString();
                nome = dr["Nome"].ToString();
                cidade = dr["Provincia"].ToString();
                brr = dr["Bairro"].ToString();
                str = dr["Rua"].ToString();
                cs = dr["Casa"].ToString();
            }
            dr.Close();
            xml.WriteEndElement();

            xml.WriteStartElement("TaxRegistrationNumber");
            xml.WriteString(nif);
            xml.WriteEndElement();

            xml.WriteStartElement("TaxAccountingBasis");
            xml.WriteString("A");
            xml.WriteEndElement();

            xml.WriteStartElement("CompanyName");
            xml.WriteString(nome);
            xml.WriteEndElement();

            xml.WriteStartElement("BusinessName");
            xml.WriteString(crB);
            xml.WriteEndElement();

            xml.WriteStartElement("CompanyAddress");
            xml.WriteStartElement("AdressDetail");
            xml.WriteString(str + ", " + cs);
            xml.WriteEndElement();

            xml.WriteStartElement("City");
            xml.WriteString(cidade);
            xml.WriteEndElement();

            //xml.WriteStartElement("PostalCode");
            //xml.WriteString("000");
            //xml.WriteEndElement();

            xml.WriteStartElement("Country");
            xml.WriteString("AO");
            xml.WriteEndElement();
            xml.WriteEndElement();

            xml.WriteStartElement("FiscalYear");
            xml.WriteString((Convert.ToDateTime(dti).Year).ToString());
            xml.WriteEndElement();

            xml.WriteStartElement("StartDate");
            xml.WriteString(dti.ToString());
            xml.WriteEndElement();

            xml.WriteStartElement("EndDate");
            xml.WriteString(dtf.ToString());
            xml.WriteEndElement();

            xml.WriteStartElement("CurrencyCode");
            xml.WriteString("AOA");
            xml.WriteEndElement();

            xml.WriteStartElement("DateCreated");
            xml.WriteString(DateTime.Now.ToString("yyyy-MM-dd"));
            xml.WriteEndElement();

            xml.WriteStartElement("TaxEntity");
            xml.WriteString("Global");
            xml.WriteEndElement();

            xml.WriteStartElement("ProductCompanyTaxID");
            xml.WriteString("5000712388");
            xml.WriteEndElement();

            xml.WriteStartElement("SoftwareValidationNumber");
            xml.WriteString("0/AGT/2021");
            xml.WriteEndElement();

            xml.WriteStartElement("ProductID");
            xml.WriteString("Oberon/StarTech Corp");
            xml.WriteEndElement();

            xml.WriteStartElement("ProductVersion");
            xml.WriteString("1.2.9");
            xml.WriteEndElement();

            xml.WriteStartElement("Telephone");
            xml.WriteString("+244941745581/+244921884988");
            xml.WriteEndElement();

            //xml.WriteStartElement("Email");
            //xml.WriteString("startech.corporation@gmail.com");
            //xml.WriteEndElement();


            xml.WriteEndElement();
            //CB

            //MASTER
            xml.WriteStartElement("MasterFiles");

            //CUSTUMERS TABLE
            xml.WriteStartElement("Custumer");

            xml.WriteStartElement("CustumerID");
            xml.WriteString("Consumidor Final");
            xml.WriteEndElement();

            xml.WriteStartElement("AccountID");
            xml.WriteString("Desconhecido");
            xml.WriteEndElement();

            xml.WriteStartElement("CustumerTaxID");
            xml.WriteString("XXXXXXXXXXX");
            xml.WriteEndElement();

            xml.WriteStartElement("CompanyName");
            xml.WriteString("Consumidor Final");
            xml.WriteEndElement();

            //BILLING TABLE
            xml.WriteStartElement("BillingAddress");

            xml.WriteStartElement("AddressDetail");
            xml.WriteString("Desconhecido");
            xml.WriteEndElement();

            xml.WriteStartElement("City");
            xml.WriteString("Desconhecido");
            xml.WriteEndElement();

            xml.WriteStartElement("Country");
            xml.WriteString("AO");
            xml.WriteEndElement();
            xml.WriteEndElement();
            //END BILLING

            //SHIP TABLE
            xml.WriteStartElement("ShipToAddress");
            xml.WriteStartElement("AddressDetail");
            xml.WriteString("Desconhecido");
            xml.WriteEndElement();

            xml.WriteStartElement("City");
            xml.WriteString("Desconhecido");
            xml.WriteEndElement();

            xml.WriteStartElement("Country");
            xml.WriteString("AO");
            xml.WriteEndElement();
            xml.WriteEndElement();
            //END SHIP
            xml.WriteStartElement("SelfBillingIndicator");
            xml.WriteString(0.ToString());
            xml.WriteEndElement();
            xml.WriteEndElement();
            //END CUSTUMERS

            //PRODUCTS TABLE
            int nop = 0;
            cm = new SqlCommand("SELECT COUNT(Id_Compra) as noent FROM COMPRAS WHERE DATA_COMPRA >= '" + dti + "' AND DATA_COMPRA <= '" + dtf + "'", cn.connect());
            dr = cm.ExecuteReader();
            if (dr.Read())
                nop = int.Parse(dr["noent"].ToString());
            dr.Close();
            for (int i = 1; i <= nop; i++)
            {
                cm = new SqlCommand("SELECT * FROM PRODUTOS INNER JOIN COMPRAS ON COMPRAS.ID_PRODUTO = PRODUTOS.ID INNER JOIN CATEGORIAS ON CATEGORIAS.ID_CATEGORIA = PRODUTOS.TIPO_PRODUTO WHERE DATA_COMPRA >= '" + dti + "' AND DATA_COMPRA <= '" + dtf + "' AND Id_Compra = '" + i + "'", cn.connect());
                dr = cm.ExecuteReader();
                if (dr.Read())
                {
                    xml.WriteStartElement("Product");
                    xml.WriteStartElement("ProductType");
                    xml.WriteString("P");
                    xml.WriteEndElement();

                    xml.WriteStartElement("ProductCode");
                    xml.WriteString(dr["Id"].ToString());
                    xml.WriteEndElement();

                    xml.WriteStartElement("ProductGroup");
                    xml.WriteString(dr["Categoria"].ToString());
                    xml.WriteEndElement();

                    xml.WriteStartElement("ProductDescription");
                    xml.WriteString(dr["Nome_Produto"].ToString());
                    xml.WriteEndElement();

                    xml.WriteStartElement("ProductNumberCode");
                    xml.WriteString(dr["Codigo_Barra"].ToString());
                    xml.WriteEndElement();
                    xml.WriteEndElement();

                    //TAX TABLE
                    xml.WriteStartElement("TaxTableEntry");
                    xml.WriteStartElement("TaxType");
                    xml.WriteString(dr["Tipo_Imposto"].ToString());
                    xml.WriteEndElement();

                    xml.WriteStartElement("TaxCountryRegion");
                    xml.WriteString("AO");
                    xml.WriteEndElement();

                    xml.WriteStartElement("TaxCode");
                    xml.WriteString(dr["Codigo_Taxa"].ToString());
                    xml.WriteEndElement();

                    xml.WriteStartElement("Description");
                    String desc = "";
                    if (dr["Tipo_Imposto"].ToString() == "IVA")
                    {
                        if (dr["Codigo_Taxa"].ToString() == "ISE")
                            desc = "IVA Isento";
                        if (dr["Codigo_Taxa"].ToString() == "NOR")
                            desc = "Normal";
                        if (dr["Codigo_Taxa"].ToString() == "OUT")
                            desc = "Outros";
                    }

                    if (dr["Tipo_Imposto"].ToString() == "IS")
                        desc = dr["IVA"].ToString();
                    xml.WriteString(desc);
                    xml.WriteEndElement();

                    xml.WriteStartElement("TaxPercentage");
                    xml.WriteString(double.Parse(dr["IVA"].ToString()).ToString("N2", df));
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                    //END TAX
                }
                dr.Close();
            }
            //END PRODUCTS
            //xml.WriteEndElement();
            xml.WriteEndElement();
            //MT

            //SourceDocument
            xml.WriteStartElement("SourceDocuments");
            xml.WriteStartElement("Payments");
            int idf = 0;
            //nbEntries
            xml.WriteStartElement("NumberOfEntries");
            cm = new SqlCommand("SELECT COUNT(id_factura) as idf FROM Factura WHERE Data_Emissao >= '" + dti + "' AND Data_Emissao <= '" + dtf + "'", cn.connect());
            dr = cm.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["idf"].ToString()))
                {
                    idf = int.Parse(dr["idf"].ToString());
                    xml.WriteString(dr["idf"].ToString());
                }
                else
                    xml.WriteString(0.ToString());
            dr.Close();
            xml.WriteEndElement();
            //nbEntries
            double vt = 0, gT = 0;
            try
            {
                cm = new SqlCommand("SELECT SUM(MONTANTE) as gt FROM Gastos WHERE DATA >= '" + dti + "' AND DATA <= '" + dtf + "'", cn.connect());
                dr = cm.ExecuteReader();
                if (dr.Read())
                    if (dr["gt"].ToString() != "")
                    if (double.Parse(dr["gt"].ToString()) != 0)
                        gT = double.Parse(dr["gt"].ToString());
                dr.Close();
            }
            catch (Exception)
            {
                throw;
            }

            try
            {
                cm = new SqlCommand("SELECT SUM(Valor_Pagar) as Vt FROM Pagamentos WHERE DATA_PAGAMENTO >= '" + dti + "' AND DATA_PAGAMENTO <= '" + dtf + "'", cn.connect());
                dr = cm.ExecuteReader();
                if (dr.Read())
                    if (double.Parse(dr["Vt"].ToString()) != 0)
                        vt = double.Parse(dr["Vt"].ToString());
                dr.Close();

                xml.WriteStartElement("TotalDebit");
                xml.WriteString(double.Parse(gT.ToString()).ToString("N2", df));
                xml.WriteEndElement();

                vt -= gT;
                xml.WriteStartElement("TotalCredit");
                xml.WriteString(double.Parse(vt.ToString()).ToString("N2", df));
                xml.WriteEndElement();

                //Payment duplicate with for
                for (int i = 1; i <= idf; i++)
                {
                    xml.WriteStartElement("Payment");
                    int idff = 0, dfi = 0;
                    string tip = "", tsimp = "", gt = "", totDesc = "";
                    cm = new SqlCommand("SELECT ft.id_factura as idf, ft.Numero_Factura as nfF, ft.Data_Emissao as dtf, ft.Hora_Emissao as Hf, pg.Total_Imposto as toI, pg.Total_Desconto as totD, pg.Forma_Pagamento as fpg, pg.Valor_Pagar as pdpr, pg.Valor_Entregue as ve, pg.Data_Pagamento as dtpg, pg.Hora_Pagamento as Hp, pg.Cliente_Final as clf, P.nome_completo as employ FROM Factura as ft INNER JOIN Pagamentos as pg ON pg.id = ft.Pagamento_id INNER JOIN Compras as cp ON cp.Pagamento_id = pg.id INNER JOIN Produtos as pd ON pd.id = cp.Id_Produto INNER JOIN PESSOAL P ON P.Id = pg.Funcionario WHERE ft.id_factura = '" + i + "'", cn.connect());
                    dr = cm.ExecuteReader();
                    if (dr.Read())
                    {

                        //xml.WriteStartElement("PaymentType");
                        //xml.WriteString("RC");
                        //xml.WriteEndElement();
                        dfi = int.Parse(dr["idf"].ToString());
                        tip = dr["toI"].ToString();
                        gt = dr["pdpr"].ToString();
                        totDesc = dr["totD"].ToString();
                        tsimp = (double.Parse(gt) - double.Parse(tip)).ToString("N2", df);

                        xml.WriteStartElement("paymentRefNo");
                        xml.WriteString("FR " + dr["nfF"].ToString());
                        xml.WriteEndElement();

                        //xml.WriteStartElement("Hash");
                        //xml.WriteString("0");
                        //xml.WriteEndElement();

                        xml.WriteStartElement("Period");
                        xml.WriteString(Convert.ToDateTime(dr["dtf"].ToString()).Month.ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("TransactionDate");
                        xml.WriteString(Convert.ToDateTime(dr["dtf"].ToString()).ToString("yyyy-MM-dd"));
                        xml.WriteEndElement();

                        xml.WriteStartElement("PaymentType");
                        xml.WriteString("RC");
                        xml.WriteEndElement();

                        xml.WriteStartElement("SystemID");
                        xml.WriteString(dr["idf"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("DocumentStatus");
                        xml.WriteStartElement("PaymentStatus");
                        xml.WriteString("N");
                        xml.WriteEndElement();

                        xml.WriteStartElement("PaymentStatusDate");
                        xml.WriteString(Convert.ToDateTime(dr["dtpg"].ToString()).ToString("yyyy-MM-dd") + " " + dr["Hp"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("SourceID");
                        xml.WriteString(dr["employ"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("SourcePayment");
                        xml.WriteString("P");
                        xml.WriteEndElement();

                        xml.WriteEndElement();

                        xml.WriteStartElement("PaymentMethod");
                        xml.WriteStartElement("PaymentMechanism");
                        xml.WriteString(dr["fpg"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("PaymentAmount");
                        xml.WriteString(dr["ve"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("PaymentDate");
                        xml.WriteString(Convert.ToDateTime(dr["dtf"].ToString()).ToString("yyyy-MM-dd"));
                        xml.WriteEndElement();

                        xml.WriteEndElement();

                        xml.WriteStartElement("SourceID");
                        xml.WriteString(dr["employ"].ToString());
                        xml.WriteEndElement();

                        xml.WriteStartElement("SystemEntryDate");
                        xml.WriteString(Convert.ToDateTime(dr["Hf"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"));
                        xml.WriteEndElement();

                        xml.WriteStartElement("CostumerID");
                        xml.WriteString(dr["clf"].ToString());
                        xml.WriteEndElement();
                    }
                    dr.Close();

                    if (dfi != 0)
                    {
                        SqlCommand cmm = new SqlCommand("SELECT MAX(Id_Compra) as cp FROM Compras INNER JOIN pagamentos on pagamentos.id = Compras.Pagamento_id inner join factura on factura.Pagamento_id = pagamentos.id where id_factura = '" + dfi + "'", cn.connect());
                        dr = cmm.ExecuteReader();
                        if (dr.Read())
                        {
                            idff = int.Parse(dr["cp"].ToString());
                            dr.Close();
                            for (int n = 1; n <= idff; n++)
                            {
                                cm = new SqlCommand("SELECT * FROM Compras INNER JOIN pagamentos on pagamentos.id = Compras.Pagamento_id inner join factura on factura.Pagamento_id = pagamentos.id WHERE id_factura = '" + dfi + "' AND Id_Compra = '" + n + "'", cn.connect());
                                dr = cm.ExecuteReader();
                                if (dr.Read())
                                {
                                    xml.WriteStartElement("Line");

                                    xml.WriteStartElement("LineNumber");
                                    xml.WriteString(n.ToString());
                                    xml.WriteEndElement();

                                    xml.WriteStartElement("SourceDocumentID");

                                    xml.WriteStartElement("OriginatingON");
                                    xml.WriteString(dr["Numero_Factura"].ToString());
                                    xml.WriteEndElement();

                                    xml.WriteStartElement("InvoiceDate");
                                    xml.WriteString(Convert.ToDateTime(dr["Data_Emissao"].ToString()).ToString("yyyy-MM-dd"));
                                    xml.WriteEndElement();

                                    xml.WriteEndElement();

                                    //xml.WriteStartElement("DebitAmount");
                                    //xml.WriteString((int.Parse(dr["Quantidade"].ToString()) * double.Parse(dr["Preco"].ToString())).ToString());
                                    //xml.WriteEndElement();
                                    xml.WriteEndElement();
                                }
                                dr.Close();
                            }
                        }
                        dr.Close();

                        //DocumentT
                        xml.WriteStartElement("DocumentTotals");

                        xml.WriteStartElement("TaxPayable");
                        xml.WriteString(double.Parse(tip.ToString()).ToString("N2", df));
                        xml.WriteEndElement();

                        xml.WriteStartElement("NetTotal");
                        xml.WriteString(tsimp);
                        xml.WriteEndElement();

                        xml.WriteStartElement("GrossTotal");
                        xml.WriteString(double.Parse(gt.ToString()).ToString("N2", df));
                        xml.WriteEndElement();

                        //DESCONTO
                        xml.WriteStartElement("Settlement");
                        xml.WriteStartElement("SettlementAmount");
                        xml.WriteString(double.Parse(totDesc.ToString()).ToString("N2", df));
                        xml.WriteEndElement();
                        xml.WriteEndElement();

                        xml.WriteEndElement();
                        //DT

                        //Currency Code
                        xml.WriteStartElement("Currency");

                        xml.WriteStartElement("CurrencyCode");
                        xml.WriteString("AOA");
                        xml.WriteEndElement();

                        xml.WriteStartElement("CurrencyAmount");
                        xml.WriteString(double.Parse(gt.ToString()).ToString("N2", df));
                        xml.WriteEndElement();

                        xml.WriteEndElement();
                        //CC

                        //Withholding
                        xml.WriteStartElement("WithholdingTax");
                        xml.WriteStartElement("WithholdingTaxType");
                        xml.WriteString(double.Parse(tip.ToString()).ToString("N2", df));
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                        //WT
                    }
                    xml.WriteEndElement();
                    //END PAYMENT
                }
            }
            catch(SqlException)
            {
                Console.WriteLine("Possível erro na conexão com o Banco de Dados.");
            }
            //Inv
            xml.WriteEndElement();
            xml.WriteEndElement();
            //SD

            //int inc = 1;

            //for (int i = 1; i <= 2; i++)
            //{
            //    xml.WriteStartElement("der");
            //    xml.WriteStartAttribute("nItem");
            //    xml.WriteString(inc.ToString());
            //    xml.WriteEndAttribute();

            //    xml.WriteStartElement("Prod");
            //    xml.WriteStartElement("cProd");
            //    xml.WriteString("2");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("cEAN");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("xProd");
            //    xml.WriteString("TELHA COMERCIAL ROMANA - VIDRO");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("NCN");
            //    xml.WriteString("0039232");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("CFOP");
            //    xml.WriteString("9903");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("uCom");
            //    xml.WriteString("CX");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("qCom");
            //    xml.WriteString("200.000");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("vProd");
            //    xml.WriteString("863.90");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("cEANTrib");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("uTrib");
            //    xml.WriteString("CX");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("qTrib");
            //    xml.WriteString("200.000");
            //    xml.WriteEndElement();

            //    xml.WriteStartElement("vUnTrib");
            //    xml.WriteString("4.3195");
            //    xml.WriteEndElement();

            //    xml.WriteEndElement();
            //    xml.WriteEndElement();
            //    inc++;
            //}

            //xml.WriteEndElement();
            xml.WriteEndElement();
            //xml.WriteEndDocument();
            xml.Close();
            cn.connect().Close();
        }
    }
}
