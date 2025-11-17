using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmStore
{
    class Lista
    {
        public String codigo { get; set; }
        public String codigo_pro { get; set; }
        public String produto { get; set; }
        public String fornecedor { get; set; }
        public String produtor { get; set; }
        public float preco { get; set; }
        public float preco_compra { get; set; }
        public int quantidade {get;set;}
        public String tipo { get; set; }
        public float VP { get; set; }
        public DateTime dt_vencimento { get; set; }
        public DateTime hora_compra { get; set; }
        public String quantidade_compra { get; set; }
        public String formula { get; set; }
        public float troco { get; set; }
        public float iva { get; set; }
        public String cliente { get; set; }
        public float desconto { get; set; }

        public float lucro { get; set; }

        public float valor_Pagar
        {
            get
            {
                return (quantidade * preco);
            }
        }

        public float totImposto
        {
            get
            {
                return (iva * preco);
            }
        }

        public float vlPagar
        {
            get
            {
                return ((totImposto + valor_Pagar) - desconto);
            }
        }

        public float totIva
        {
            get
            {
                return (preco * quantidade) * (iva / 100);
            }
        }

        public float trocoCons
        {
            get
            {
                return (Math.Abs(valor_Pagar - vlPagar));
            }
        }

        public String cdb
        {
            get
            {
                if (this.codigo_pro == "0")
                    return "-";
                else
                    return codigo_pro;
            }
        }

        public int tele1 { get; set; }
        public int tele2 { get; set; }
        public String tele22 {
            get
            {
                if (int.Parse(tele2.ToString()) == 0)
                    return "-";
                else
                    return tele2.ToString(); 
            }
        }
        public String nome { get; set; }
        public String nif { get; set; }
        public String email { get; set; }
        public String fax { get; set; }
        public String emailAlt { get; set; }
        public String provincia { get; set; }
        public String municipio { get; set; }
        public String bairro { get; set; }
        public String rua { get; set; }
    }
}
