<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Inventario._Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Inventario de Productos</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .formulario { margin-bottom: 20px; border: 1px solid #ccc; padding: 15px; width: 400px; }
        .grid-container { margin-top: 20px; }
        table { width: 100%; }
        td { padding: 5px; }
        .boton-guardar { background-color: #28a745; color: white; padding: 10px; border: none; cursor: pointer; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Registro de Inventario</h2>

        <div class="formulario">
            <table>
                <tr>
                    <td>Nombre:</td>
                    <td><asp:TextBox ID="TextBoxNombre" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Precio:</td>
                    <td><asp:TextBox ID="TextBoxPrecio" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Categoría:</td>
                    <td><asp:TextBox ID="TextBoxCategoria" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Stock:</td>
                    <td><asp:TextBox ID="TextBoxStock" runat="server" TextMode="Number"></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="ButtonGuardar" runat="server" Text="Guardar Producto" 
                            OnClick="ButtonGuardar_Click" CssClass="boton-guardar" />
                    </td>
                </tr>
            </table>
        </div>

        <div class="grid-container">
            <h3>Lista de Productos</h3>
            <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%">
                <AlternatingRowStyle BackColor="White" />
                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                <RowStyle BackColor="#EFF3FB" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>