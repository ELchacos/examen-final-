<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Banco.CapaPresentacion.Inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>ExamenUH - Inicio</title>
    <link rel="stylesheet" type="text/css" href="/css/Preguntas.css" />
</head>
<body class="exam-page">
    <form id="form1" runat="server" class="exam-form">
        <header class="exam-header">
            <h1>ExamenUH</h1>
            <p class="exam-subtitle">
                <asp:Label ID="lblnombre" runat="server" Text=""></asp:Label>
            </p>
        </header>

        <main>
            <section class="question-card">
                <h2 class="section-title">Examen final de Programación 2</h2>
                <p>El examen tiene preguntas de selección única. Puedes avanzar y regresar con
                   <strong>Anterior</strong> y <strong>Siguiente</strong>; tus respuestas se guardan solas.
                   Se aprueba con <strong>70</strong>.</p>
                <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje-error"></asp:Label>
            </section>

            <div class="exam-actions">
                <asp:Button ID="btnSalir" runat="server" Text="Cerrar sesión" OnClick="btnSalir_Click" CssClass="exam-button exam-button-secondary" />
                <asp:Button ID="btnHistorial" runat="server" Text="Ver historial" OnClick="btnHistorial_Click" CssClass="exam-button exam-button-secondary" />
                <asp:Button ID="btnIniciar" runat="server" Text="Iniciar examen" OnClick="btnIniciar_Click" CssClass="exam-button exam-button-primary" />
            </div>
        </main>
    </form>
</body>
</html>
