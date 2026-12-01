<%@ Page Title="Listado de Turnos" Language="C#" MasterPageFile="~/Web/Master/Site.Master" AutoEventWireup="true" CodeBehind="ListarTurnos.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.ListarTurnos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../../Assets/Css/ListarTurnos.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="listado-container">
        <h2 style="margin-left: 40px">Listado de Turnos </h2>
        <hr />

        <section class="card">
            <h3><asp:Label ID="LblTitulo"  runat="server" Text="Filtrado de Turnos"></asp:Label></h3>
             <!-- Filtros -->
            <asp:Panel ID="pnlFiltroTurnos" runat="server" DefaultButton="BtnFiltro">
                <div class="filter-bar-horizontal">
                    <div class="filter-group">
                        <label>Busqueda (Paciente):</label>
                        <asp:TextBox ID="txtBusqueda" runat="server" CssClass="form-control" Placeholder="Apellido o Nombre"></asp:TextBox>
                    </div>

                    <div class="filter-group">
                        <label>Estado del Turno:</label>
                        <asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Seleccione un estado" Value="" />
                            <asp:ListItem Text="Pendiente" Value="Pendiente" />
                            <asp:ListItem Text="Presente" Value="Presente" />
                            <asp:ListItem Text="Ausente" Value="Ausente" />
                            <asp:ListItem Text="Todos los estados" Value="Todos los estados" />
                        </asp:DropDownList>
                    </div>

                    <div class="filter-group">
                        <label>Fecha Desde:</label>
                        <asp:TextBox ID="txtFechaDesde" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="filter-group">
                        <label>Fecha Hasta:</label>
                        <asp:TextBox ID="txtFechaHasta" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>

               </div>
                <div class="filter-actions">
                    <asp:Button ID="BtnFiltro" Text="Aplicar Filtros" runat="server" CssClass="btn btn-primary" OnClick="BtnFiltro_Click" />
                    <asp:Button ID="btnMostrarTodos" Text="Mostrar Todos" runat="server" CssClass="btn btn-secondary" OnClick="btnMostrarTodos_Click" CausesValidation="false" />    
                    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-feedback" Font-Bold="True"></asp:Label>
                </div>
            </asp:Panel>
            <div class="table-responsive">
                <br />


                <asp:GridView ID="GridViewListado" runat="server" AutoGenerateColumns="False" AllowPaging="True" PageSize="5"
                    DataKeyNames="IdTurno" CssClass="grid-turnos"
                    OnPageIndexChanging="GridViewListado_PageIndexChanging" OnRowCommand="GridViewListado_RowCommand"
                    EmptyDataText="No se encontraron turnos con los filtros seleccionados.">
                    <Columns>
                        <asp:BoundField DataField="FechadelTurno" HeaderText="Fecha de Atencion" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="HorariodelTurno" HeaderText="Horario de Atencion" />
                        <asp:BoundField DataField="NombrePaciente" HeaderText="Paciente" />
                        <asp:BoundField DataField="EspecialidadMedico" HeaderText="Especialidad del Medico" />
                        <asp:BoundField DataField="NombreMedico" HeaderText="Medico/a" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <asp:Label ID="lblEstadoTurno" runat="server" Text='<%# Eval("Estado") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Marcar">
                            <ItemTemplate>
                                <asp:Button ID="btnPresente" runat="server" Text="Presente" CommandName="MarcarPresente" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-secondary" UseSubmitBehavior="false" />
                                <asp:Button ID="btnAusente" runat="server" Text="Ausente" CommandName="MarcarAusente" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-secondary" UseSubmitBehavior="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Observaciones">
                            <ItemTemplate>
                                <asp:TextBox ID="txtObservaciones" runat="server" Text='<%# Bind("Observaciones") %>' CssClass="form-control" MaxLength="100" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actualizar">
                            <ItemTemplate>
                                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CommandName="ActualizarTurno" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-primary" UseSubmitBehavior="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="grid-pager" />
                </asp:GridView>
                   
            </div>

        </section>
    </div>
</asp:Content>