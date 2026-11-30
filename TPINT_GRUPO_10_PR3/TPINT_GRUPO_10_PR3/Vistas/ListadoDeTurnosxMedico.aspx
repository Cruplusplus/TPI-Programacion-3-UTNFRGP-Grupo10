<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="ListadoDeTurnosxMedico.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.WebForm3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Listado de Turnos por Médico</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Listado de Turnos por Médico</h2>
    <div>
        <label>Turnos asignados al médico: </label>
        <asp:Label ID="lblNombreMedico" runat="server"></asp:Label>
    </div>
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">

    <Columns>

        <asp:BoundField DataField="Fecha" HeaderText="Fecha" />
        <asp:BoundField DataField="Hora" HeaderText="Hora" />
        <asp:BoundField DataField="Paciente" HeaderText="Paciente" />

        <asp:ButtonField 
            ButtonType="Button"
            Text="Presente"
            CommandName="Presente" />

        <asp:ButtonField 
            ButtonType="Button"
            Text="Ausente"
            CommandName="Ausente" />

    </Columns>

</asp:GridView>
</asp:Content>