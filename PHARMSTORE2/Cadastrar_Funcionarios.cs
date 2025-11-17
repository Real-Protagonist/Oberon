using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using School2;
using PharmStore;

namespace PHARMSTORE2
{
    public partial class Cadastrar_Funcionarios : Form
    {
        Funcoes verifica = new Funcoes();
        Connect dta = new Connect();
        SqlCommand command;

        private String genero = "M", doc = "BI";

        private void brBI_CheckedChanged(object sender, EventArgs e)
        {
            doc = "B.I.";
            this.txtBI.Hint = "Nº B.I.";
        }

        private void brMasculino_CheckedChanged(object sender, EventArgs e)
        {
            if (this.brMasculino.Checked == true)
                this.genero = "M";
        }

        private void brFeminino_CheckedChanged(object sender, EventArgs e)
        {
            if (this.brFeminino.Checked == true)
                this.genero = "F";
        }

        private void Cadastrar_Funcionarios_Load(object sender, EventArgs e)
        {
            this.genero = "M";
            this.dtEntrada.Value = DateTime.UtcNow;
            this.dtNascimento.Value = DateTime.UtcNow;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancelar o processo de cadastro.\nProsseguir?","Cancelar Cadastro", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.limpa();
        }

        public Cadastrar_Funcionarios()
        {
            InitializeComponent();
        }

        private void limpa()
        {
            this.txtNome.Clear();
            this.txtUtNome.Clear();
            this.txtNomePai.Clear();
            this.txtNomeMae.Clear();
            this.txtEmail.Clear();
            this.txtBairro.Clear();
            this.txtBI.Clear();
            this.txtNacionalidade.Clear();
            this.txtMunicipio.Clear();
            this.txtObs.Clear();
            this.txtRua.Clear();
            this.txtTel1.Clear();
            this.txtTelefone2.Clear();
            this.txtSalario.Clear();
            this.txtProvincia.Clear();
            this.txtCasa.Clear();
            this.brMasculino.Checked = true;
            this.brBI.Checked = true;
            this.lblErroBI.Text = "";
            this.lblErroTel2.Text = "";
            this.lblErroTel1.Text = "";
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            LICENSE lc = new LICENSE();


            int nome = 0, Unome = 0, tel1 = 0, tell1 = 0, tell2 = 0, nomePV = 1, nomeMV = 1, nCasaV = 0;
            String nbi = "-", nomeP = "-", nomeM = "-", nCasa = "";

            if (verifica.valida(this.txtNome.Text.TrimEnd()))
                this.lblErroNome.Text = "Campo Obrigatório!";
            else
            {
                this.lblErroNome.Text = "";
                nome = 1;
            }

            if (verifica.valida(this.txtUtNome.Text.TrimEnd()))
                this.lblErroUNome.Text = "Campo Obrigatório!";
            else
            {
                this.lblErroUNome.Text = "";
                Unome = 1;
            }

            if (!verifica.valida(this.txtNomePai.Text))
                if (!verifica.validaStr(this.txtNomePai.Text))
                    nomeP = this.txtNomePai.Text;
                else
                {
                    this.lblErroNomePai.Text = "Formato invalido para nome.";
                    nomePV = 0;
                }

            if (!verifica.valida(this.txtNomeMae.Text))
                if (!verifica.validaStr(this.txtNomeMae.Text))
                    nomeM = this.txtNomeMae.Text;
                else
                {
                    this.lblErroNomeMae.Text = "Formato invalido para nome.";
                    nomeMV = 0;
                }

            if (verifica.valida(this.txtTel1.Text))
                this.lblErroTel1.Text = "Campo Obrigatório!";
            else
            {
                if (!verifica.validaInt(this.txtTel1.Text))
                    this.lblErroTel1.Text = "Número invalido!";
                else
                {
                    if (verifica.tamanho(this.txtTel1.Text))
                    {
                        this.lblErroTel1.Text = "";
                        tel1 = 1;
                        tell1 = int.Parse(this.txtTel1.Text);
                    }
                    else
                        this.lblErroTel1.Text = "Número invalido!";
                }
            }

            if (!verifica.valida(this.txtTelefone2.Text))
            {
                if (!verifica.validaInt(this.txtTelefone2.Text))
                    this.lblErroTel2.Text = "Número invalido!";
                else
                {
                    if (verifica.tamanho(this.txtTelefone2.Text))
                    {
                        this.lblErroTel2.Text = "";
                        tell2 = int.Parse(this.txtTelefone2.Text);
                    }
                    else
                        this.lblErroTel2.Text = "Número invalido!";
                }
            }

            if (this.brBI.Checked != false)
                if (verifica.valida(this.txtBI.Text.TrimEnd()))
                    this.lblErroBI.Text = "Preencha o campo!";
                else
                {
                    this.lblErroBI.Text = "";
                    nbi = this.txtBI.Text.TrimEnd();
                }

            //if (verifica.valida(this.txtProvincia.Text.TrimEnd()))
            //    this.lblErrorProvincia.Text = "Campo Obrigatório!";
            //else
            //{
            //    this.lblErrorProvincia.Text = "";
            //    prov = 1;
            //}

            //if (verifica.valida(this.txtSalario.Text))
            //    this.lblSalario.Text = "Preencher o campo!";
            //else
            //{
            //    if (!verifica.validaFloat(this.txtSalario.Text))
            //        this.lblSalario.Text = "O valor não é valida!";
            //    else
            //    {
            //        salario = float.Parse(this.txtSalario.Text);
            //        this.lblSalario.Text = "";
            //        vS = 1;
            //    }
            //}

            if (!String.IsNullOrEmpty(this.txtCasa.Text))
            {
                this.lblCasa.Text = "";
                nCasa = this.txtCasa.Text;
                nCasaV = 1;
            }
            else
                nCasaV = 1;

            int idF = 0;
            if (nome == 1 && Unome == 1 && tel1 == 1 && nomeMV == 1 && nomePV == 1 && nCasaV != 0)
            {
                if (lc.vrfL() <= 0)
                    MessageBox.Show("O Software expirou!\nContacte o fornecedor para adquirir uma licença válida.", "Produto Expirado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                else
                {
                    dta.connect().Open();
                    command = new SqlCommand("INSERT INTO Pessoal(nome_completo, nome_pai, nome_mae, sexo, tipo_doc, numero_doc, nacionalidade, Tel1, Tel2, Email, OBS, data_entrada, data_nascimento, estado_civil) VALUES('" + (txtNome.Text + " " + txtUtNome.Text) + "', '" + nomeP + "', '" + nomeM + "', '" + genero + "', '" + doc + "', '" + nbi + "', '" + txtNacionalidade.Text.TrimEnd() + "', '" + tell1 + "', '" + tell2 + "', '" + txtEmail.Text.TrimEnd() + "', '" + txtObs.Text.TrimEnd() + "', '" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', '" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "', '" + this.cbStCivil.Text + "')", dta.connect());
                    int n = command.ExecuteNonQuery();
                    if (n > 0)
                    {
                        command = new SqlCommand("SELECT ID FROM Pessoal WHERE nome_completo LIKE '" + (txtNome.Text + " " + this.txtUtNome.Text) + "' AND numero_doc LIKE '" + this.txtBI.Text + "'", dta.connect());
                        SqlDataReader read = command.ExecuteReader();
                        if (read.Read())
                            idF = int.Parse(read["ID"].ToString());
                        read.Close();
                        command = new SqlCommand("INSERT INTO Endereco_Funcionarios(Província, Municipio, Bairro, Rua, Casa_Nº, IdFuncionario) VALUES('" + txtProvincia.Text.TrimEnd() + "', '" + txtMunicipio.Text.TrimEnd() + "', '" + txtBairro.Text.TrimEnd() + "', '" + txtRua.Text.TrimEnd() + "', '" + nCasa + "', '" + idF + "')", dta.connect());
                        command.ExecuteNonQuery();
                        MessageBox.Show("Funcionário cadastrado com sucesso!");
                        this.limpa();
                    }
                }

                //if (fl != 0)
                ////{
                //    byte[] foto = null;
                //    int opt = 0, opt1 = 0;

                    //if (this.btnSalvar.Text != "Salvar" || imageLocation != "")
                    //{
                    //    if (verifica.valida(imageLocation))
                    //    {
                    //        var option = MessageBox.Show("Pretende cadastrar o funcionário sem uma foto?", "AVISO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    //        if (option == DialogResult.Yes)
                    //            opt = 1;
                    //        else
                    //            opt1 = 1;
                    //    }
                    //    else
                    //    {
                    //        FileStream stream = new FileStream(imageLocation, FileMode.Open, FileAccess.Read);
                    //        BinaryReader br = new BinaryReader(stream);
                    //        foto = br.ReadBytes((int)stream.Length);
                    //    }
                    //}

                    //    try
                    //    {
                    //        dta.connect().Open();
                    //        if (opt1 == 0)
                    //        {
                    //            if (opt != 0)
                    //                if (this.btnSalvar.Text != "Salvar")
                    //                    command = new SqlCommand("INSERT INTO Funcionarios(PrimeiroNome, Sobrenome, NomePai, NomeMae, Sexo, Doc, NBI, Nacionalidade, Tel1, Tel2, Email, OBS, Turno, Salario, Data_Entrada, Data_Nascimento) VALUES('" + txtNome.Text + "', '" + txtUtNome.Text + "', '" + nomeP + "', '" + nomeM + "', '" + genero + "', '" + doc + "', '" + nbi + "', '" + txtNacionalidade.Text.TrimEnd() + "', '" + tell1 + "', '" + tell2 + "', '" + txtEmail.Text.TrimEnd() + "', '" + txtObs.Text.TrimEnd() + "', '" + cbTurno.Text.TrimEnd() + "', '" + salario + "', '" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', '" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "')", dta.connect());
                    //                else
                    //                    command = new SqlCommand("UPDATE Funcionarios SET PrimeiroNome = '" + this.txtNome.Text + "', NomePai='" + nomeP + "', NomeMae='" + nomeM + "', Sexo='" + this.genero + "', Doc='" + doc + "', NBI='" + nbi + "', Nacionalidade='" + this.txtNacionalidade.Text + "', Tel1='" + tell1 + "', Tel2='" + tell2 + "', Email='" + txtEmail.Text + "', OBS='" + this.txtObs.Text + "', Turno='" + this.cbTurno.Text + "', Salario='" + salario + "', Data_Entrada='" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', Data_Nascimento='" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "' WHERE PrimeiroNome LIKE '%" + this.txtSearch.Text + "%'", dta.connect());
                    //            else
                    //            {
                    //                if (this.btnSalvar.Text != "Salvar")
                    //                {
                    //                    command = new SqlCommand("INSERT INTO Funcionarios(PrimeiroNome, Sobrenome, NomePai, NomeMae, Sexo, Doc, NBI, Nacionalidade, Tel1, Tel2, Email, OBS, Turno, Salario, Data_Entrada, Data_Nascimento, Foto) VALUES('" + txtNome.Text + "', '" + txtUtNome.Text + "', '" + nomeP + "', '" + nomeM + "', '" + genero + "', '" + doc + "', '" + nbi + "', '" + txtNacionalidade.Text.TrimEnd() + "', '" + tell1 + "', '" + tell2 + "', '" + txtEmail.Text.TrimEnd() + "', '" + txtObs.Text.TrimEnd() + "', '" + cbTurno.Text.TrimEnd() + "', '" + salario + "', '" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', '" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "',@foto)", dta.connect());
                    //                    command.Parameters.Add(new SqlParameter("@foto", foto));
                    //                }
                    //                else
                    //                {
                    //                    if (this.imageLocation != "")
                    //                    {
                    //                        command = new SqlCommand("UPDATE Funcionarios SET PrimeiroNome = '" + this.txtNome.Text + "', NomePai='" + nomeP + "', NomeMae='" + nomeM + "', Sexo='" + this.genero + "', Doc='" + doc + "', NBI='" + nbi + "', Nacionalidade='" + this.txtNacionalidade.Text + "', Tel1='" + tell1 + "', Tel2='" + tell2 + "', Email='" + txtEmail.Text + "', OBS='" + this.txtObs.Text + "', Turno='" + this.cbTurno.Text + "', Salario='" + salario + "', Data_Entrada='" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', Data_Nascimento='" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "', Foto=@foto WHERE PrimeiroNome LIKE '%" + this.txtSearch.Text + "%'", dta.connect());
                    //                        command.Parameters.Add(new SqlParameter("@foto", foto));
                    //                    }
                    //                    else
                    //                        command = new SqlCommand("UPDATE Funcionarios SET PrimeiroNome = '" + this.txtNome.Text + "', NomePai='" + nomeP + "', NomeMae='" + nomeM + "', Sexo='" + this.genero + "', Doc='" + doc + "', NBI='" + nbi + "', Nacionalidade='" + this.txtNacionalidade.Text + "', Tel1='" + tell1 + "', Tel2='" + tell2 + "', Email='" + txtEmail.Text + "', OBS='" + this.txtObs.Text + "', Turno='" + this.cbTurno.Text + "', Salario='" + salario + "', Data_Entrada='" + this.dtEntrada.Value.ToString("yyyy-MM-dd") + "', Data_Nascimento='" + this.dtNascimento.Value.ToString("yyyy-MM-dd") + "' WHERE PrimeiroNome LIKE '%" + this.txtSearch.Text + "%'", dta.connect());
                    //                }
                    //            }
                    //            command.ExecuteNonQuery();

                    //            command = new SqlCommand("SELECT IdFuncionario FROM Funcionarios WHERE PrimeiroNome LIKE '" + txtNome.Text + "'", dta.Connect());
                    //            SqlDataReader read = command.ExecuteReader();
                    //            if (read.Read())
                    //                idF = int.Parse(read["IdFuncionario"].ToString());
                    //            read.Close();

                    //            if (this.btnSalvar.Text != "Salvar")
                    //                command = new SqlCommand("INSERT INTO Endereco_Funcionarios(Província, Municipio, Bairro, Rua, Casa_Nº, IdFuncionario) VALUES('" + txtProvincia.Text.TrimEnd() + "', '" + txtMunicipio.Text.TrimEnd() + "', '" + txtBairro.Text.TrimEnd() + "', '" + txtRua.Text.TrimEnd() + "', '" + nCasa + "', '" + idF + "')", dta.connect());
                    //            else
                    //                command = new SqlCommand("UPDATE Endereco_Funcionarios SET Província='" + this.txtProvincia.Text + "',Municipio='" + this.txtMunicipio.Text + "',Bairro='" + this.txtBairro.Text + "',Rua='" + this.txtRua.Text + "', Casa_Nº='" + nCasa + "' WHERE IdFuncionario='" + idF + "'", dta.connect());
                    //            if (this.dgvFuncao.Rows.Count == 0)
                    //                MessageBox.Show("Não atribuida nenhuma função para o funcionário.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //            else
                    //                n1 = command.ExecuteNonQuery();
                    //            if (n1 > 0)
                    //            {
                    //                for (int i = 0; i < this.dgvFuncao.Rows.Count; i++)
                    //                {
                    //                    if (i == 0)
                    //                        cmm = new SqlCommand("UPDATE Funcionarios SET Funcao = '" + this.dgvFuncao.Rows[i].Cells[0].Value.ToString() + "' WHERE PrimeiroNome LIKE '" + this.txtNome.Text + "' AND SobreNome LIKE '" + this.txtUtNome.Text + "'", dta.connect());
                    //                    else
                    //                        cmm = new SqlCommand("UPDATE Funcionarios SET Funcao1 = '" + this.dgvFuncao.Rows[i].Cells[0].Value.ToString() + "' WHERE PrimeiroNome LIKE '" + this.txtNome.Text + "' AND SobreNome LIKE '" + this.txtUtNome.Text + "'", dta.connect());
                    //                    cmm.ExecuteNonQuery();
                    //                }

                    //                if (this.btnSalvar.Text != "Salvar")
                    //                    MessageBox.Show("Funcionario '" + txtNome.Text + "' cadastrado com sucesso!");
                    //                else
                    //                {
                    //                    MessageBox.Show("Funcionário '" + txtNome.Text + "' atualizado com sucesso!");
                    //                    if (this.txtNome.Enabled == true)
                    //                    {
                    //                        this.txtNome.Enabled = false;
                    //                        this.pb1.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtUtNome.Enabled == true)
                    //                    {
                    //                        this.txtUtNome.Enabled = false;
                    //                        this.pb2.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtNomePai.Enabled == true)
                    //                    {
                    //                        this.txtNomePai.Enabled = false;
                    //                        this.pb3.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtNomeMae.Enabled == true)
                    //                    {
                    //                        this.txtNomeMae.Enabled = false;
                    //                        this.pb4.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtNacionalidade.Enabled == true)
                    //                    {
                    //                        this.txtNacionalidade.Enabled = false;
                    //                        this.pb7.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtBI.Enabled == true)
                    //                    {
                    //                        this.txtBI.Enabled = false;
                    //                        this.pb8.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtTel1.Enabled == true)
                    //                    {
                    //                        this.txtTel1.Enabled = false;
                    //                        this.pb9.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtEmail.Enabled == true)
                    //                    {
                    //                        this.txtEmail.Enabled = false;
                    //                        this.pb10.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtTelefone2.Enabled == true)
                    //                    {
                    //                        this.txtTelefone2.Enabled = false;
                    //                        this.pb11.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.dtEntrada.Enabled == true)
                    //                    {
                    //                        this.dtEntrada.Enabled = false;
                    //                        this.pb12.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtProvincia.Enabled == true)
                    //                    {
                    //                        this.txtProvincia.Enabled = false;
                    //                        this.pb13.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtMunicipio.Enabled == true)
                    //                    {
                    //                        this.txtMunicipio.Enabled = false;
                    //                        this.pb14.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtBairro.Enabled == true)
                    //                    {
                    //                        this.txtBairro.Enabled = false;
                    //                        this.pb15.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtRua.Enabled == true)
                    //                    {
                    //                        this.txtRua.Enabled = false;
                    //                        this.pb16.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtObs.Enabled == true)
                    //                    {
                    //                        this.txtObs.Enabled = false;
                    //                        this.pb17.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.cbFuncao.Enabled == true)
                    //                    {
                    //                        this.cbFuncao.Enabled = false;
                    //                        this.pb18.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.cbTurno.Enabled == true)
                    //                    {
                    //                        this.cbTurno.Enabled = false;
                    //                        this.pb19.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtSalario.Enabled == true)
                    //                    {
                    //                        this.txtSalario.Enabled = false;
                    //                        this.pb20.Image = Resources.icons8_Pencil;
                    //                    }
                    //                    if (this.txtCasa.Enabled == true)
                    //                    {
                    //                        this.txtCasa.Enabled = false;
                    //                        this.pb21.Image = Resources.icons8_Pencil;
                    //                    }
                    //                }
                    //                this.txtNome.Clear();
                    //                this.txtUtNome.Clear();
                    //                this.txtNomePai.Clear();
                    //                this.txtNomeMae.Clear();
                    //                this.txtEmail.Clear();
                    //                this.txtBairro.Clear();
                    //                this.txtBI.Clear();
                    //                this.txtNacionalidade.Clear();
                    //                this.txtMunicipio.Clear();
                    //                this.txtObs.Clear();
                    //                this.txtRua.Clear();
                    //                this.txtTel1.Clear();
                    //                this.txtTelefone2.Clear();
                    //                this.txtSalario.Clear();
                    //                this.txtProvincia.Clear();
                    //                this.txtCasa.Clear();
                    //                this.brMasculino.Checked = true;
                    //                this.brBI.Checked = true;
                    //                this.lblErroBI.Text = "";
                    //                this.lblErroTel2.Text = "";
                    //                this.lblErroTel1.Text = "";
                    //            }
                    //        }
                    //    }
                    //    catch
                    //    {
                    //        MessageBox.Show("Erro ao efectuar o processo!", "Aviso - Internal Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    }
                    //    finally
                    //    {
                    //        dta.connect().Close();
                    //    }
                    //}
                    //else
                    //    MessageBox.Show("A sua licença do produto encotra-se fora do praso.\n\nContacte o fornecedor.");

                //}
            }
            dta.connect().Close();
        }
    }
}
