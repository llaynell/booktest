<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Books.aspx.cs" Inherits="Books.WebForms.Books" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Books - Web Forms</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <header><a href="Books.aspx">Books Web Forms</a></header>
        <main>
            <h1>Books</h1>
            <p><a class="button" href="BookEdit.aspx">Create a book</a></p>

            <asp:Repeater ID="BooksRepeater" runat="server">
                <HeaderTemplate>
                    <table>
                        <thead>
                            <tr>
                                <th>Title</th>
                                <th>Author</th>
                                <th>Publication year</th>
                                <th>Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%#: Eval("Title") %></td>
                        <td><%#: Eval("Author") %></td>
                        <td><%#: Eval("PublicationYear") %></td>
                        <td>
                            <a href='<%# "BookDetails.aspx?id=" + Eval("Id") %>'>View</a> |
                            <a href='<%# "BookEdit.aspx?id=" + Eval("Id") %>'>Edit</a>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </main>
    </form>
</body>
</html>
