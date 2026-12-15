<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="Banco.CapaPresentacion.Preguntas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Examen final</title>
    <link rel="stylesheet" type="text/css" href="/css/Preguntas.css" />
</head>
<body class="exam-page">
    <form id="form1" runat="server" class="exam-form">
        <header class="exam-header">
            <h1>Examen final</h1>
            <p class="exam-subtitle">Lee cada pregunta y selecciona la respuesta correcta.</p>
        </header>

        <main>
            <section class="question-card">
                <h2 class="section-title">Pregunta</h2>
                <asp:Label ID="lblpregunta" runat="server" Text="Label" CssClass="question-text"></asp:Label>
            </section>

            <section class="answers-card">
                <h2 class="section-title">Respuestas</h2>
                <div class="answers-list">
                    <asp:RadioButton ID="RadioButton1" runat="server" GroupName="Respuestas" CssClass="respuesta" />
                    <asp:RadioButton ID="RadioButton2" runat="server" GroupName="Respuestas" CssClass="respuesta" />
                    <asp:RadioButton ID="RadioButton3" runat="server" GroupName="Respuestas" CssClass="respuesta" />
                    <asp:RadioButton ID="RadioButton4" runat="server" GroupName="Respuestas" CssClass="respuesta" />
                </div>
            </section>

            <div class="exam-actions">
                <asp:Button ID="btnAnterior" runat="server" Text="Anterior" OnClick="btnAnterior_Click" CssClass="exam-button exam-button-secondary" />
                <asp:Button ID="btnsiguiente" runat="server" Text="Siguiente" OnClick="btnsiguiente_Click" CssClass="exam-button exam-button-primary" />
            </div>
        </main>
    </form>
</body>
</html>
