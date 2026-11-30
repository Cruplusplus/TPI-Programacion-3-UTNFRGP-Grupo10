using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TPINT_GRUPO_10_PR3.Negocio;

namespace TPINT_GRUPO_10_PR3.Vistas
{
    public partial class ListarTurnos : System.Web.UI.Page
    {
        private readonly TurnoBLL negocioTurno = new TurnoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrilla();
            }
        }

        protected void BtnFiltro_Click(object sender, EventArgs e)
        {
            GridViewListado.PageIndex = 0;
            lblMensaje.Text = string.Empty;
            CargarGrilla();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = string.Empty;
            ddlFiltroEstado.SelectedIndex = 0;
            txtFechaDesde.Text = string.Empty;
            txtFechaHasta.Text = string.Empty;
            GridViewListado.PageIndex = 0;
            lblMensaje.Text = string.Empty;
            CargarGrilla();
        }

        protected void GridViewListado_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridViewListado.PageIndex = e.NewPageIndex;
            CargarGrilla();
        }

        protected void GridViewListado_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "MarcarPresente" &&
                e.CommandName != "MarcarAusente" &&
                e.CommandName != "ActualizarTurno")
                return;

            // Cuando hay paginación, Container.DataItemIndex puede ser >= 5 si no se ajusta por página,
            // por eso tomamos el índice dentro de la página actual:
            int indexGlobal = Convert.ToInt32(e.CommandArgument);
            int indexFilaPagina = indexGlobal % GridViewListado.PageSize;

            if (indexFilaPagina < 0 || indexFilaPagina >= GridViewListado.Rows.Count)
                return;

            int idTurno = Convert.ToInt32(GridViewListado.DataKeys[indexFilaPagina].Value);
            GridViewRow fila = GridViewListado.Rows[indexFilaPagina];
            TextBox txtObs = fila.FindControl("txtObservaciones") as TextBox;
            string observacion = txtObs != null ? txtObs.Text.Trim() : string.Empty;

            try
            {

                if (e.CommandName == "MarcarPresente")
                {
                        negocioTurno.ActualizarAsistenciaObservacion(idTurno, true, observacion, out string mensaje1);
                        MostrarMensaje("Turno marcado como Presente.", esError: false);
                }

                else if (e.CommandName == "MarcarAusente")
                {
                    negocioTurno.ActualizarAsistenciaObservacion(idTurno, false, observacion, out string mensaje);
                    MostrarMensaje("Turno marcado como Ausente.", esError: false);
                }
                else if (e.CommandName == "ActualizarTurno")
                {
                    negocioTurno.ActualizarObservacion(idTurno, observacion, out string mensaje);
                    MostrarMensaje("Observaciones actualizadas.", esError: false);
                }

                CargarGrilla();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, esError: true);
            }
        }

        private void CargarGrilla()
        {
            try
            {
                string busqueda = txtBusqueda.Text.Trim();
                string estado = ddlFiltroEstado.SelectedValue;

                DateTime? fechaDesde = null;
                if (DateTime.TryParseExact(txtFechaDesde.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dDesde))
                    fechaDesde = dDesde.Date;

                DateTime? fechaHasta = null;
                if (DateTime.TryParseExact(txtFechaHasta.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dHasta))
                    fechaHasta = dHasta.Date;

                DataTable dt = negocioTurno.ListarTurnos(busqueda, estado, fechaDesde, fechaHasta);
                GridViewListado.DataSource = dt;
                GridViewListado.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, esError: true);
            }
        }

        private void MostrarMensaje(string mensaje, bool esError)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = esError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }
    }
}