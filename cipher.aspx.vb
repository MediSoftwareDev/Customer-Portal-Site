Imports System.Data


Public Class cipher
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        ''Dim Zoho As String = CGZoho.APIMethod("sendcampaign", "CampaignsAPI", "&campaignkey=ec6f4d9b527579563b7ccb94295c5eec44b5077c3a9b178f")
        Dim Zoho As String = CGZoho.APIMethod("recentcampaigns", "CampaignsAPI", "&sort=desc&campaignkey=41999425a5240884b6f93d28fcfffe03")
        ''https://campaigns.zoho.com/api/recentcampaigns?authtoken=41999425a5240884b6f93d28fcfffe03&scope=CampaignsAPI&sort=desc
        Dim myZohoResponse As String = CGZoho.GetMostRecentCampaign(Zoho)
        Dim myZohoClone As String = ""

        If myZohoResponse <> "" Then
            Response.Write("most recent campaign is: " & myZohoResponse & "<br /><br />Cloning campaign....")
            myZohoClone = CGZoho.APIMethod("xml/clonecampaign", "CampaignsAPI", "&campaigninfo=<xml><fl val=""campaignname"">Advisory Bulletin- New Customer Portal Alert Posted</fl><fl val=""subject"">Advisory Bulletin- New Customer Portal Alert Posted</fl><fl val=""oldcampaignkey"">ec6f4d9b527579563b7ccb94295c5eec44b5077c3a9b178f</fl><fl val=""from_name"">Medicount Management, Inc.</fl><fl val=""reply_to"">info@medicount.com</fl><fl val=""encode_type"">UTF-8</fl></xml>")
            Response.Write("cloning status = " & myZohoClone & "<br /><br />")
        Else
            Response.Write("No alert campaign found.<br /><br />")
        End If


        Response.Write("Please enter a password to use:")
        Dim password As String = "CG Marketing Communications and that's a fact Jack."
        Response.Write("<br />Please enter a string to encrypt:")
        Dim plaintext As String = "foobar"

        Response.Write("<br /><br />Your encrypted string is:")

        ''Dim encryptedstring As String = CGCipher.Encrypt(plaintext, password)
        ''Response.Write("<br >" + encryptedstring)
        Response.Write("<br /><br />Your decrypted string is:")
        Dim decryptedstring As String = CGCipher.Decrypt("rRMWbQG21qIDFMsJUV0lDE6XrzgMlhErYpGBjAG0fzf8YX1gXTaUGwGkIkw/XqBa0LufZdcmok/RRh+LhYdFLkV7hl0eYMYpWCheAzDCMgror/pCyuuhbP7aTf4U0k7Z", "Medicount Management, Inc.")
        Response.Write("<br />" + decryptedstring)





    End Sub

End Class