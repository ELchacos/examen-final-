<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="Banco.CapaPresentacion.Historial" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Historial de intentos</title>
    <link rel="stylesheet" type="text/css" href="/css/Preguntas.css" />
</head>
<body class="exam-page">
    <form id="form1" runat="server" class="exam-form">
        <header class="exam-header">
            <h1>Historial</h1>
            <p class="exam-subtitle"><asp:Label ID="lblSubtitulo" runat="server" Text=""></asp:Label></p>
        </header>

        <main>
            <section class="answers-card">
                <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje-error"></asp:Label>
                <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="false" CssClass="tabla"
                    EmptyDataText="Todavía no hay intentos.">
                    <Columns>
                        <asp:BoundField DataField="IdIntento" HeaderText="N.º" />
                        <asp:BoundField DataField="NombreCompleto" HeaderText="Estudiante" />
                        <asp:BoundField DataField="FechaInicio" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="Nota" HeaderText="Nota" DataFormatString="{0:0.##}" />
                        <asp:BoundField DataField="Estado" HeaderText="Resultado" />
                        <asp:HyperLinkField Text="Ver detalle" DataNavigateUrlFields="IdIntento"
                            DataNavigateUrlFormatString="Notafinal.aspx?id={0}" />
                    </Columns>
                </asp:GridView>
            </section>

            <div class="exam-actions">
                <span></span>
                <asp:Button ID="btnInicio" runat="server" Text="Volver al inicio" OnClick="btnInicio_Click" CssClass="exam-button exam-button-primary" />
            </div>
        </main>
    </form>
</body>
</html>
