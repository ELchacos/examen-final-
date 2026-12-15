<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Notafinal.aspx.cs" Inherits="Banco.CapaPresentacion.Notafinal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
           <h1>Nota Final</h1>
            <br />
        </div>
        
        <div>
            <label>Su nota final es:</label>
            <asp:Label ID="lblNotaFinal" runat="server" Text="Label"></asp:Label>

        </div>
    </form>
</body>
</html>
