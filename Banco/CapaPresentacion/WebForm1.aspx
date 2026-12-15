<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Banco.CapaPresentacion.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            height: 165px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Iniciar Sesión</h2>
        </div>
        <div class="auto-style1">
            <label id="Label1" runat="server" text="Usuario">Usuario:<br />
            </label>
            <asp:TextBox ID="txtusuario" runat="server" TextMode="Email" required></asp:TextBox>
            <br />
            Contrasena:<br />
            <label id="Label2" runat="server" text="Contraseña"></label>
            <asp:TextBox ID="txtcontrasena" runat="server" TextMode="Password" required></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btniniciar" runat="server" Text="Iniciar Sesión" OnClick="btniniciar_Click" />
        </div>
    </form>
</body>
</html>
