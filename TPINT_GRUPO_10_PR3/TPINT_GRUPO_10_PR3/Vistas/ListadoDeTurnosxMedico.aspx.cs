using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System;
using System.Data;
using TPINT_GRUPO_10_PR3.Negocio;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class ListadoTurnosXMedico : System.Web.UI.Page
    {
        private TurnoBLL negocio = new TurnoBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblNombreMedico.Text = Session["NombreUser"].ToString();

                int idMedico = Convert.ToInt32(Session["IdMedico"]);

                DataTable dt = negocio.TurnosxMedico(idMedico);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}