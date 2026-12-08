Imports System
Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Web
Imports System.Net.Security
Imports System.Xml

''Mike's test campaign api list key (list name: "EMS Campaign API Names"): ec6f4d9b5275795652549ada13dc5a3c3d2af3e628508ae6

''Tim's full subscriber list key: ec6f4d9b52757956a9fb9faefa4e1a091185630859ca1fd0

''To get a campaign key, do a "recentcampaigns" API call (see below).

''Clone campaign: 
''https://campaigns.zoho.com/api/xml/clonecampaign?authtoken=e62a0ea8d9ebc1ad2d96852af28b4b4c&scope=CampaignsAPI&version=1&campaigninfo=<xml><fl val="campaignname">New Alert Posted Clone</fl><fl val="subject">New Alert Posted - Test</fl><fl val="oldcampaignkey">ec6f4d9b52757956df7ff0371639ad2906e495b3773da282</fl><fl val="from_name">Medicount Management, Inc.</fl><fl val="from_add">info@medicount.com</fl><fl val="reply_to">info@medicount.com</fl><fl val="encode_type">UTF-8</fl></xml>&resfmt=XML


''Get list info:        https://campaigns.zoho.com/api/getlistsubscribers?authtoken=e62a0ea8d9ebc1ad2d96852af28b4b4c&scope=CampaignsAPI&listkey=ec6f4d9b5275795652549ada13dc5a3c3d2af3e628508ae6&sort=asc&status=active&resfmt=XML
''Add members to list:  https://campaigns.zoho.com/api/addlistsubscribersinbulk?authtoken=e62a0ea8d9ebc1ad2d96852af28b4b4c&scope=CampaignsAPI&listkey=ec6f4d9b5275795652549ada13dc5a3c3d2af3e628508ae6&resfmt=XML&emailids=mtaylorcg@gmail.com

''SEND CAMPAIGN METHOD: https://www.zoho.com/campaigns/newhelp/api/send-campaign.html
'' https://campaigns.zoho.com/api/sendcampaign
''https://campaigns.zoho.com/api/sendcampaign?scope=CampaignsAPI&authtoken=[APIAuthentication_Token]&campaignkey=[campaignkey]&resfmt=[XML|JSON]&version=1
''https://campaigns.zoho.com/api/recentcampaigns?authtoken=41999425a5240884b6f93d28fcfffe03&scope=CampaignsAPI&sort=desc
''https://campaigns.zoho.com/api/getmailinglists?authtoken=e62a0ea8d9ebc1ad2d96852af28b4b4c&scope=CampaignsAPI&sort=asc&resfmt=XML
''my personal auth token for my email address/account: 41999425a5240884b6f93d28fcfffe03;  Medicount auth token (Tim):e62a0ea8d9ebc1ad2d96852af28b4b4c

Public Class CGZoho
    Public Shared zohourl As String = "https://campaigns.zoho.com/api/"
    Private Shared _main As String

    Public Shared Function Main() As String
        Dim result As String = APIMethod("sendcampaign", "CampaignsAPI", "&campaignkey=ec6f4d9b527579563b7ccb94295c5eec44b5077c3a9b178f") ''an example ec6f4d9b52757956ff3ee02b0ea8bc653d2af3e628508ae6
        Return (result)
    End Function

    Public Shared Function APIMethod(ByVal methodname As String, ByVal scope As String, ByVal AdditionalParams As String) As String
        Dim uri As String = zohourl & methodname & "?"
        Dim postContent As String = "scope=" & scope
        postContent = postContent & "&authtoken=41999425a5240884b6f93d28fcfffe03" & AdditionalParams & "&resfmt=XML&version=1"  ''e62a0ea8d9ebc1ad2d96852af28b4b4c

        Dim result As String = AccessCampaign(uri, postContent)
        Return result
    End Function

    Public Shared Function AccessCampaign(ByVal url As String, ByVal postcontent As String) As String
        ''Dim authInfo As String = "Tnewcomb@medicount.com/tnewk6395"
        Dim request As WebRequest = WebRequest.Create(url)
        request.Method = "POST"
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postcontent)
        ''request.Headers.Add("Authorization", "Basic " + authInfo)
        request.ContentType = "application/x-www-form-urlencoded"
        request.ContentLength = byteArray.Length
        Dim dataStream As Stream = request.GetRequestStream()
        dataStream.Write(byteArray, 0, byteArray.Length)
        dataStream.Close()
        Dim response As WebResponse = request.GetResponse()
        dataStream = response.GetResponseStream()
        Dim reader As StreamReader = New StreamReader(dataStream)
        Dim responseFromServer As String = reader.ReadToEnd()
        reader.Close()
        dataStream.Close()
        response.Close()
        Return responseFromServer
    End Function

    Public Shared Function GetMostRecentCampaign(ByVal XMLString As String) As String
        Dim doc As XmlDocument = New XmlDocument()
        Dim nodelist As XmlNodeList = doc.SelectNodes(".//recent-campaigns/campaign")
        Dim strReturn As String = ""
        Dim strLatestRecord As String = ""

        doc.LoadXml(XMLString)
        nodelist = doc.GetElementsByTagName("campaign")

        For Each node As XmlElement In nodelist
            strLatestRecord = node.GetAttribute("no").ToString()
            ''If strLatestRecord = "1" Then
            If node.SelectSingleNode("fl[@val='campaign_name']").InnerXml.ToString().IndexOf("Portal Alert") > -1 Then
                strReturn = node.SelectSingleNode("fl[@val='campaign_key']").InnerXml.ToString()
                Return strReturn

            End If
            ''End If

        Next

        Return strReturn


    End Function


End Class

