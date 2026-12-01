<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TPINT_GRUPO_10_PR3.Vistas.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Login</title>
    <link href="../../Assets/Css/Login.css" rel="stylesheet" type="text/css" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-wrapper">
            <section class="login-card">
                <h2>Iniciar Sesion</h2>

                <div class="campo">
                    <label for="txtUsername">Usuario</label>
                    <input type="text" id="txtUsername" runat="server" class="input" />
                    <br />
                    <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="txtUsername" ErrorMessage="Debe completar el campo para poder iniciar sesion" ValidationGroup="LoginGroup"></asp:RequiredFieldValidator>
                </div>

                <div class="campo">
                    <label for="txtPassword">Contraseña</label>
                    <input type="password" id="txtPassword" runat="server" class="input" />
                    <br />
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Debe completar la contraseña para poder iniciar sesion" ValidationGroup="LoginGroup"></asp:RequiredFieldValidator>
                    <br />
                    <asp:LinkButton ID="lbtnRecovery" runat="server" PostBackUrl="~/Web/Vistas/Recovery.aspx" CssClass="link-volver" CausesValidation="false">¿Olvidaste tu contraseña?</asp:LinkButton>
                </div>

                <div>
                    <input type="submit" id="btnLogin" value="Iniciar Sesion" runat="server" class="btn-login" OnServerClick="btnLogin_Click" ValidationGroup="LoginGroup" />
                </div>
            </section>
        </div>
    </form>
</body>
</html>