<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="terms.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.terms-container{
max-width:1000px;
margin:auto;
padding:40px 20px;
font-family:Segoe UI;
line-height:1.7;
color:#333;
}

.terms-container h1{
margin-bottom:20px;
font-weight:600;
}

.terms-container h2{
margin-top:30px;
font-size:20px;
font-weight:600;
color:#735c54;
}

.terms-container p{
margin-bottom:12px;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="height:120px;background:#735c54;"></div>


    <div class="terms-container">

<h1>Terms and Conditions</h1>

<p>
Welcome to <strong>JewelleryDuniya</strong>. By accessing or using our website, you agree to comply with and be bound by the following terms and conditions. Please read them carefully before using our services.
</p>


<h2>1. Use of Website</h2>

<p>
By using this website, you confirm that you are at least 18 years old or accessing the website under the supervision of a parent or guardian. You agree to use the website only for lawful purposes and in accordance with these terms.
</p>


<h2>2. Products and Pricing</h2>

<p>
We strive to ensure that all product descriptions, images, and prices are accurate. However, errors may occur occasionally. JewelleryDuniya reserves the right to correct any errors and update product information at any time without prior notice.
</p>

<p>
Prices of products may change without notice depending on market conditions, availability, or other factors.
</p>


<h2>3. Orders and Payments</h2>

<p>
When placing an order on our website, you agree that all information provided is accurate and complete. Orders are subject to acceptance and availability.
</p>

<p>
JewelleryDuniya reserves the right to cancel or refuse any order if fraudulent activity or incorrect information is suspected.
</p>


<h2>4. Shipping and Delivery</h2>

<p>
We aim to process and deliver orders as quickly as possible. Delivery times may vary depending on location, courier services, and other factors beyond our control.
</p>

<p>
JewelleryDuniya is not responsible for delays caused by courier companies or unforeseen circumstances.
</p>


<h2>5. Returns and Refunds</h2>

<p>
Return and refund policies may vary depending on the product category. Please refer to our Return Policy page for complete information regarding returns, exchanges, and refunds.
</p>


<h2>6. User Accounts</h2>

<p>
Users are responsible for maintaining the confidentiality of their account credentials. JewelleryDuniya will not be liable for any loss resulting from unauthorized access to your account.
</p>


<h2>7. Intellectual Property</h2>

<p>
All content on this website including images, logos, designs, and text are the property of JewelleryDuniya and are protected by copyright laws. Unauthorized use or reproduction is strictly prohibited.
</p>


<h2>8. Limitation of Liability</h2>

<p>
JewelleryDuniya shall not be liable for any direct or indirect damages resulting from the use of our website, including but not limited to product misuse, delays in delivery, or technical issues.
</p>


<h2>9. Changes to Terms</h2>

<p>
We reserve the right to update or modify these Terms and Conditions at any time. Continued use of the website after changes are posted constitutes acceptance of the updated terms.
</p>


<h2>10. Contact Information</h2>

<p>
If you have any questions regarding these Terms and Conditions, please contact us at:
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
