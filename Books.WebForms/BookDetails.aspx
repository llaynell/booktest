<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookDetails.aspx.cs" Inherits="Books.WebForms.BookDetails" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Book details - Web Forms</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <header><a href="Books.aspx">Books Web Forms</a></header>
        <main>
            <h1>Book details</h1>

            <asp:Panel ID="ErrorPanel" runat="server" CssClass="validation-summary-errors" Visible="false">
                <asp:Literal ID="ErrorLiteral" runat="server" Mode="Encode" />
            </asp:Panel>

            <asp:Panel ID="BookPanel" runat="server">
                <dl>
                    <dt>Title</dt>
                    <dd><asp:Literal ID="TitleLiteral" runat="server" Mode="Encode" /></dd>
                    <dt>Author</dt>
                    <dd><asp:Literal ID="AuthorLiteral" runat="server" Mode="Encode" /></dd>
                    <dt>Publication year</dt>
                    <dd><asp:Literal ID="PublicationYearLiteral" runat="server" Mode="Encode" /></dd>
                    <dt>Table of contents</dt>
                    <dd>
                        <iframe class="contents-preview" sandbox title="Table of contents"
                                srcdoc="<%: ContentsHtml %>"></iframe>
                    </dd>
                </dl>

                <details>
                    <summary>Stored XML</summary>
                    <pre><asp:Literal ID="ContentsXmlLiteral" runat="server" Mode="Encode" /></pre>
                </details>

                <p class="actions">
                    <asp:HyperLink ID="EditLink" runat="server" Text="Edit" />
                    <asp:Button ID="DeleteButton" runat="server" Text="Delete"
                        OnClick="DeleteButton_Click"
                        OnClientClick="return confirm('Are you sure you want to delete this book?');" />
                    <a href="Books.aspx">Back to list</a>
                </p>
            </asp:Panel>
        </main>
    </form>
</body>
</html>
