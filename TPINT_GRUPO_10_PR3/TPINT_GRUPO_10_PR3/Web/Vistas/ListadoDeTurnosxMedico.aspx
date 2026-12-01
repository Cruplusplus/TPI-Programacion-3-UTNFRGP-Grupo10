<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web/Master/Site.Master" CodeBehind="ListadoDeTurnosxMedico.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.ListadoTurnosXMedico" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Listado de Turnos por Medico</title>
    <link href="../../Assets/Css/ListadoDeTurnosxMedico.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="turnos-medico-wrapper">
        <div class="turnos-medico-card">
            <h2>Listado de Turnos por Medico</h2>
            <div class="medico-info-banner">
                <label>Turnos asignados al medico:</label>
                <asp:Label ID="lblNombreMedico" runat="server" CssClass="medico-nombre-valor"></asp:Label>
            </div>
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-feedback"></asp:Label>
            <div class="tabla-turnos-container">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"
                    DataKeyNames="IdTurno" OnRowCommand="GridView1_RowCommand"
                    CssClass="tabla-turnos" GridLines="None"
                    EmptyDataText="No hay turnos asignados para este medico."
                    EmptyDataRowStyle-CssClass="tabla-vacia">
                    <Columns>
                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Hora" HeaderText="Hora" />
                        <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                        <asp:TemplateField HeaderText="Observacion">
                        <ItemTemplate>
                        <asp:TextBox ID="txtObservacion" runat="server" 
                         Text='<%# Eval("Observacion") %>' 
                         CssClass="input-observacion" 
                         placeholder="Escribir observacion..." 
                         onkeydown="return event.keyCode != 13;" />
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Presente">
                            <ItemTemplate>
                                <asp:Button ID="btnPresente" runat="server" Text="Presente" CommandName="Presente" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn-asistencia btn-presente" UseSubmitBehavior="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ausente">
                            <ItemTemplate>
                                <asp:Button ID="btnAusente" runat="server" Text="Ausente" CommandName="Ausente" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn-asistencia btn-ausente" UseSubmitBehavior="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>