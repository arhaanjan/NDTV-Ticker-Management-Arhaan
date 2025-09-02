<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="Schedule_Arhaan_2.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Schedule</title>
    <style>
        
        body{
            background-color:ghostwhite;
        }
        h1{
            text-align:center;
            color:darkred;
        }

        .txtbox{
            border-radius:8px;
            margin-top:15px;
            height:25px;
            width:240px;
            

        }
        .btn_sb{
            margin-top: 10px;
            background-color: deepskyblue;
            color:white;
            border-radius:8px;
            cursor:pointer;
            width:200px
        }
        h2{
            font-size:20px;
            color:green;
        }
        .offAir{
            border-radius:8px;
            background-color:red;
            color:aliceblue;
            font-weight:bold;
            float:right;
        }
        .gridClass{
            width:60%;
            background-color:#fff;
            font-family: Calibri;
             border: solid 1px #525252;
            
        }
        .gridClass th{
            color:#fff;
            background-color:#000000;
            font-size:1.2em;
        }
        .gridClass .altrowClass{
            background: ghostwhite repeat-x top;
        }

        h3{
            font-size:20px;
            color:red;
        }

       .btn_on{
           border-radius:8px;
           background-color:green;
           color:aliceblue;
       }
       .btn_edt{
            border-radius:8px;
         background-color:mediumaquamarine;
         color:aliceblue;

       }

       .btn_upd{
              border-radius:8px;
              background-color:darkblue;
              color:aliceblue

       }
       .btn_can{

              border-radius:8px;
                background-color:red;
                color:aliceblue
       }
       .id{
           text-align:center;
       }









    </style>
</head>
 
<body>
    
    <form id="form1" runat="server">
        <h1>Text Headlines</h1>
        <div align="center">
            <asp:TextBox ID="txttext1"  placeholder="Enter Headline 1" runat="server"  CssClass="txtbox" />
            <br />
            
            <asp:TextBox ID="txttext2"  placeholder="Enter Headline 2" runat="server"  CssClass="txtbox"/>
            <br />
            
            <asp:TextBox ID="txttext3" placeholder="Enter Headline 3" runat="server" CssClass="txtbox" />
            <br />
            <asp:TextBox ID="txttext4"  placeholder="Enter Headline 4" runat="server"  CssClass="txtbox" />
            <br />
          
            <asp:TextBox ID="txttext5"  placeholder="Enter Headline 5" runat="server" CssClass="txtbox" />
            <br />

            <asp:Button ID="btnsubmit" Text="SUBMIT" runat="server"  OnClick="btnsubmit_Click" CssClass="btn_sb" />


        </div>
        <div>
            <h2>ON AIR Entries <asp:Button  runat="server" Text="OFF AIR" ID="btn_Offair"  OnClick="btn_Offair_Click"  CssClass="offAir"/></h2>

        </div>

        <div align="center"><asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" DataKeyNames="ID"
             CssClass="gridClass"
             AlternatingRowStyle-CssClass="altrowClass">
            <Columns>
                 <asp:BoundField DataField="ID" HeaderText="Headline ID" ItemStyle-CssClass="id" />

                 <asp:BoundField DataField="Text1" HeaderText="Text" />





            </Columns>

        </asp:GridView></div>
         <div>
     <h3>OFF AIR Entries</h3>
</div>
        <div align="center">

            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false"
           
            CssClass="gridClass"
            AlternatingRowStyle-CssClass="altrowClass"
            OnRowCommand="GridView2_RowCommand" DataKeyNames="ID,Text1,Text2,Text3,Text4,Text5"
            OnRowCancelingEdit="GridView2_RowCancelingEdit"
            OnRowEditing="GridView2_RowEditing"
            OnRowUpdating="GridView2_RowUpdating">
                <Columns>
                     <asp:TemplateField HeaderText="Action">
                     <ItemTemplate>
                         <asp:Button ID="btn_Edit" runat="server" Text="Edit" CommandName="Edit" CssClass="btn_edt" />
                     </ItemTemplate>
                     <EditItemTemplate>
                         <asp:Button ID="btn_Update" runat="server" Text="Update" CommandName="Update" CssClass="btn_upd" />
                         <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" CommandName="Cancel" CssClass="btn_can" />
                     </EditItemTemplate>
                 </asp:TemplateField>
                    <asp:TemplateField HeaderText="HEADLINE 1">
                        <ItemTemplate>
                            <%# Eval("Text1") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxt1"
                                runat="server"
                                Text='<%# Bind("Text1") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="HEADLINE 2">
                        <ItemTemplate>
                            <%# Eval("Text2") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxt2"
                                runat="server"
                                Text='<%# Bind("Text2") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="HEADLINE 3">
                        <ItemTemplate>
                            <%# Eval("Text3") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxt3"
                                runat="server"
                                Text='<%# Bind("Text3") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="HEADLINE 4">
                        <ItemTemplate>
                            <%# Eval("Text4") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxt4"
                                runat="server"
                                Text='<%# Bind("Text4") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="HEADLINE 5">
                        <ItemTemplate>
                            <%# Eval("Text5") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxt5"
                                runat="server"
                                Text='<%# Bind("Text5") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    
                  
                     <asp:TemplateField HeaderText="Action">
                     <ItemTemplate>
                         <asp:Button
                             runat="server"
                             ID="btn_ONAIR"
                             CommandName="ONAIR"
                             Text="ONAIR"
                             CssClass="btn_on"
                             CommandArgument='<%#Container.DataItemIndex%>' />

                     </ItemTemplate>
                 </asp:TemplateField>


                </Columns>








            </asp:GridView>






        </div>

    </form>
</body>
</html>
