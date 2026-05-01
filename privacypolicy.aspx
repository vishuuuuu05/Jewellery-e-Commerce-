-.<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="privacypolicy.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.policy-container{
max-width:1000px;
margin:auto;
padding:40px 20px;
font-family:Segoe UI;
line-height:1.7;
color:#333;
}

.policy-container h1{
margin-bottom:20px;
font-weight:600;
}

.policy-container h2{
margin-top:30px;
font-size:20px;
font-weight:600;
color:#735c54;
}

.policy-container p{
margin-bottom:12px;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div style="height:120px;background:#735c54;"></div>

    <div class="policy-container">

<h1>Privacy Policy</h1>

<p>
At <strong>JewelleryDuniya</strong>, we value your privacy and are committed to protecting your personal information. This Privacy Policy explains how we collect, use, and safeguard the information you provide when using our website.
</p>


<h2>1. Information We Collect</h2>

<p>
When you use our website, we may collect the following types of information:
</p>

<p>
• Personal information such as your name, email address, phone number, and shipping address when you create an account or place an order.<br>
• Payment details required to process your order.<br>
• Technical data such as browser type, IP address, and device information for security and analytics purposes.
</p>


<h2>2. How We Use Your Information</h2>

<p>
We use the information collected for the following purposes:
</p>

<p>
• To process and deliver your orders.<br>
• To communicate with you regarding your orders, account, or customer support requests.<br>
• To improve our website, services, and user experience.<br>
• To prevent fraudulent activities and enhance website security.
</p>


<h2>3. Sharing of Information</h2>

<p>
JewelleryDuniya does not sell, trade, or rent your personal information to third parties. However, we may share your information with trusted service providers such as payment gateways and shipping partners to complete your orders.
</p>


<h2>4. Data Security</h2>

<p>
We take appropriate security measures to protect your personal information from unauthorized access, disclosure, or misuse. Despite our efforts, no method of data transmission over the internet can be guaranteed to be completely secure.
</p>


<h2>5. Cookies</h2>

<p>
Our website may use cookies to enhance user experience, remember user preferences, and analyze website traffic. You may disable cookies in your browser settings if you prefer not to use them.
</p>


<h2>6. User Accounts</h2>

<p>
Users are responsible for maintaining the confidentiality of their account credentials. JewelleryDuniya is not responsible for any unauthorized use of your account.
</p>


<h2>7. Third-Party Links</h2>

<p>
Our website may contain links to external websites. JewelleryDuniya is not responsible for the privacy practices or content of third-party websites.
</p>


<h2>8. Changes to This Policy</h2>

<p>
We reserve the right to update this Privacy Policy at any time. Changes will be posted on this page, and continued use of the website will indicate acceptance of the updated policy.
</p>


<h2>9. Contact Us</h2>

<p>
If you have any questions regarding this Privacy Policy, you may contact us at:
</p>

<p>
<strong>Email:</strong> support@jewelleryduniya.com<br>
<strong>Website:</strong> www.jewelleryduniya.com
</p>


<p style="margin-top:30px;color:#777;">
Last updated: <%= DateTime.Now.ToString("dd MMM yyyy") %>
</p>

</div>



</asp:Content>

