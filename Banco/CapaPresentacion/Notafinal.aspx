<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Notafinal.aspx.cs" Inherits="Banco.CapaPresentacion.Notafinal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Resultado del examen</title>
    <link rel="stylesheet" type="text/css" href="/css/Preguntas.css" />
</head>
<body class="exam-page">
    <form id="form1" runat="server" class="exam-form">
        <header class="exam-header">
            <h1>Resultado</h1>
            <p class="exam-subtitle"><asp:Label ID="lblNombre" runat="server" Text=""></asp:Label></p>
        </header>

        <main>
            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje-error"></asp:Label>

            <asp:Panel ID="pnlResultado" runat="server">
                <section class="question-card resultado">
                    <p class="nota">Nota final: <asp:Label ID="lblNotaFinal" runat="server" Text=""></asp:Label></p>
                    <p><asp:Label ID="lblEstado" runat="server" Text=""></asp:Label></p>
                    <p><asp:Label ID="lblAciertos" runat="server" Text=""></asp:Label></p>
                </section>

                <section class="answers-card">
                    <h2 class="section-title">Preguntas que fallaste</h2>
                    <asp:GridView ID="gvFalladas" runat="server" AutoGenerateColumns="false" CssClass="tabla"
                        EmptyDataText="¡No fallaste ninguna pregunta!">
                        <Columns>
                            <asp:BoundField DataField="Pregunta" HeaderText="Pregunta" />
                            <asp:BoundField DataField="Elegida" HeaderText="Tu respuesta" />
                            <asp:BoundField DataField="Correcta" HeaderText="Respuesta correcta" />
                        </Columns>
                    </asp:GridView>
                </section>
            </asp:Panel>

            <div class="exam-actions">
                <asp:Button ID="btnHistorial" runat="server" Text="Ver historial" OnClick="btnHistorial_Click" CssClass="exam-button exam-button-secondary" />
                <asp:Button ID="btnInicio" runat="server" Text="Volver al inicio" OnClick="btnInicio_Click" CssClass="exam-button exam-button-primary" />
            </div>
        </main>
    </form>
</body>
</html>
