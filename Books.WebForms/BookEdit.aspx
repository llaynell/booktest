<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookEdit.aspx.cs" Inherits="Books.WebForms.BookEdit" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Book form - Web Forms</title>
    <link href="Styles/Site.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/quill@2.0.3/dist/quill.snow.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/quill@2.0.3/dist/quill.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <header><a href="Books.aspx">Books Web Forms</a></header>
        <main>
            <h1><asp:Literal ID="PageTitleLiteral" runat="server" Mode="Encode" /></h1>

            <asp:ValidationSummary ID="BookValidationSummary" runat="server" />
            <asp:Literal ID="ErrorLiteral" runat="server" Mode="Encode" />

            <asp:Panel ID="BookFormPanel" runat="server">
                <label for="TitleTextBox">Title</label>
                <asp:TextBox ID="TitleTextBox" runat="server" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="TitleTextBox"
                    ErrorMessage="Title is required." Display="Dynamic" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="TitleTextBox"
                    ValidationExpression="^[\s\S]{1,200}$" ErrorMessage="Title cannot exceed 200 characters." Display="Dynamic" />

                <label for="AuthorTextBox">Author</label>
                <asp:TextBox ID="AuthorTextBox" runat="server" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="AuthorTextBox"
                    ErrorMessage="Author is required." Display="Dynamic" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="AuthorTextBox"
                    ValidationExpression="^[\s\S]{1,200}$" ErrorMessage="Author cannot exceed 200 characters." Display="Dynamic" />

                <label for="PublicationYearTextBox">Publication year</label>
                <asp:TextBox ID="PublicationYearTextBox" runat="server" TextMode="Number" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="PublicationYearTextBox"
                    ErrorMessage="Publication year is required." Display="Dynamic" />
                <asp:RangeValidator runat="server" ControlToValidate="PublicationYearTextBox"
                    Type="Integer" MinimumValue="1" MaximumValue="9999"
                    ErrorMessage="Enter a valid publication year." Display="Dynamic" />

                <label for="contentsEditor">Table of contents</label>
                <div id="contentsEditor"></div>
                <asp:HiddenField ID="ContentsHtmlField" runat="server" ValidateRequestMode="Disabled" />

                <p class="actions">
                    <asp:Button ID="SaveButton" runat="server" Text="Save" OnClick="SaveButton_Click" />
                    <asp:HyperLink ID="CancelLink" runat="server" Text="Cancel" NavigateUrl="Books.aspx" />
                </p>
            </asp:Panel>
        </main>
    </form>
    <script>
        (function () {
            var contentsField = document.getElementById('<%= ContentsHtmlField.ClientID %>');
            var editorElement = document.getElementById('contentsEditor');
            var editor = new Quill(editorElement, {
                theme: 'snow'
            });

            editor.setContents(editor.clipboard.convert({
                html: contentsField.value,
                text: ''
            }));

            document.getElementById('<%= form1.ClientID %>').addEventListener('submit', function () {
                contentsField.value = editor.getSemanticHTML();
            });
        }());
    </script>
</body>
</html>
