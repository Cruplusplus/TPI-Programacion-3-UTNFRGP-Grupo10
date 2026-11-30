<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="ListadoDeTurnosxMedico.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.ListadoTurnosXMedico" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Listado de Turnos por Médico</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2 style="margin-left: 40px">Listado de Turnos por Médico</h2>
    <div>
        <label>Turnos asignados al médico: </label>
        <asp:Label ID="lblNombreMedico" runat="server"></asp:Label>
    </div>

    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"
        DataKeyNames="IdTurno" OnRowCommand="GridView1_RowCommand">
        <Columns>
            <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="Hora" HeaderText="Hora" />
            <asp:BoundField DataField="Paciente" HeaderText="Paciente" />

            <asp:TemplateField HeaderText="Observación">
                <ItemTemplate>
                    <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Eval("Observacion") %>' />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:ButtonField ButtonType="Button" Text="Presente" CommandName="Presente" />
            <asp:ButtonField ButtonType="Button" Text="Ausente" CommandName="Ausente" />
        </Columns>
    </asp:GridView>

</asp:Content>