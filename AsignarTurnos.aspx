<%@ Page Title="Asignar Turnos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AsignarTurnos.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.AsignarTurnos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Css/AsignarTurnos.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="Asignaciones-container"> 
        <h2>Asignación de Turnos</h2>
        <!-- FORMULARIO DE ASIGNACIÓN -->
        <section class="card">
            <h3><asp:Label ID="lblTituloForm" runat="server" Text="Registrar Nuevo Turno"></asp:Label></h3>

            <div class="form-grid">
                <div class="form-group">
                    <label>Especialidad:</label>
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlEspecialidades_SelectedIndexChanged">
                        <asp:ListItem Text="Seleccione una especialidad" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad" InitialValue="" ForeColor="Red" ValidationGroup="GrupoTurno">*</asp:RequiredFieldValidator>
                </div>
                    
                <div class="form-group">
                    <label>Médico:</label>
                    <asp:DropDownList ID="ddlMedico" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged">
                      <asp:ListItem Text="Seleccione un médico" Value="" />
                     </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvMedico" runat="server" ControlToValidate="ddlMedico" InitialValue=""  ForeColor="Red" ValidationGroup="GrupoTurno">*</asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <label>Fecha Disponible:</label>
                    <asp:DropDownList ID="ddlFecha" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlFechasDisponibles_SelectedIndexChanged">
                        <asp:ListItem Text="Seleccione una fecha" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="ddlFecha" InitialValue=""  ForeColor="Red" ValidationGroup="GrupoTurno">*</asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <label>Horario (Bloques de 1 hora):</label>
                    <asp:DropDownList ID="ddlHorario" runat="server" CssClass="form-control" >
                   <asp:ListItem Text="Seleccione un horario" Value="" />
                        </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvHorario" runat="server" ControlToValidate="ddlHorario" InitialValue=""  ForeColor="Red" ValidationGroup="GrupoTurno">*</asp:RequiredFieldValidator>
                </div>

                <div class="form-group">
                    <label>Paciente:</label>
                    <asp:DropDownList ID="ddlPaciente" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Seleccione un paciente" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvPaciente" runat="server" ControlToValidate="ddlPaciente" InitialValue="" ForeColor="Red" ValidationGroup="GrupoTurno">*</asp:RequiredFieldValidator>
                </div>
                </div>
            <!-- Acciones -->
            <div class="form-actions" style="margin-top: 20px;">
                <asp:Button ID="btnAsignarTurno" runat="server" Text="Asignar Turno" CssClass="btn btn-primary" OnClick="btnAsignarTurno_Click" ValidationGroup="GrupoTurno" />
                <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-feedback" Font-Bold="True"></asp:Label>
            </div>
        </section>
    </div>


</asp:Content>