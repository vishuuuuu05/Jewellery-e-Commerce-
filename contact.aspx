<%@ Page 
Title="Contact Regalia | Jewellery Store Support & Customer Care"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="contact.aspx.cs"
Inherits="contact" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<meta name="description" content="Contact Regalia jewellery store for support, product inquiries, or assistance. Reach us via phone, email, or visit our location." />

<meta name="keywords" content="contact regalia, jewellery store contact, regalia support, jewellery customer service" />

<link rel="canonical" href="https://yourdomain.com/contact.aspx" />

<meta property="og:title" content="Contact Regalia Jewellery Store" />
<meta property="og:description" content="Get in touch with Regalia for support, product information, and customer assistance." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://yourdomain.com/contact.aspx" />
<meta property="og:image" content="https://yourdomain.com/images/contact-banner.jpg" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


  <section id="breadcrumbRow" class="row">
        <h2>contact us</h2>
        <div class="row pageTitle m0">
            <div class="container">
                <h4 class="fleft">contact us</h4>
                <ul class="breadcrumb">
                    <li><a href="index.html">home</a></li>
                    <li class="active">contact us</li>
                </ul>
            </div>
        </div>
    </section>
    
  
    
    <section id="contactRow" class="row contentRowPad">
        <div class="container">
            <div class="row">
                <div class="col-sm-6">
    <div class="row m0">
        <h4 class="contactHeading heading">contact form</h4>
    </div>

    <div class="row m0 contactForm">

        <div class="row">

            <div class="col-sm-6">
                <label>Name *</label>

                <asp:TextBox 
                    ID="txtName"
                    runat="server"
                    CssClass="form-control" />
            </div>

            <div class="col-sm-6">
                <label>Email *</label>

                <asp:TextBox 
                    ID="txtEmail"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Email" />
            </div>

        </div>

        <div class="row m0">
            <label>Subject *</label>

            <asp:TextBox 
                ID="txtSubject"
                runat="server"
                CssClass="form-control" />
        </div>

        <div class="row m0">
            <label>Your Message</label>

            <asp:TextBox 
                ID="txtMessage"
                runat="server"
                CssClass="form-control"
                TextMode="MultiLine"
                Rows="5" />
        </div>

        <br />

        <asp:Button 
            ID="btnSend"
            runat="server"
            Text="Send Message"
            CssClass="btn btn-primary btn-lg filled"
            OnClick="btnSend_Click"/>

        <br /><br />

        <asp:Label 
            ID="lblMsg"
            runat="server"
            ForeColor="Green"/>

    </div>
</div>

                <div class="col-sm-6">
                    <div class="row m0">
                        <h4 class="contactHeading heading">contact info </h4>
                    </div>
                    <div class="media contactInfo">
                        <div class="media-left">
                            <i class="fas fa-map-marker"></i>
                        </div>
                        <div class="media-body">
                            <h5 class="heading">where to reach us</h5>
                            <p>You can reach us at the following address:</p>
                            <h5>LNT Road , Bhilwara</h5>
                        </div> 
                    </div> <!--contactInfo-->
                    <div class="media contactInfo">
                        <div class="media-left">
                            <i class="fas fa-envelope"></i>
                        </div>
                        <div class="media-body">
                            <h5 class="heading">Email us @</h5>
                            <p>Email your issues and suggestion for the following email addresses: </p>
                           <h5>
    <a href="mailto:cybervishu055@gmail.com">
        cybervishu055@gmail.com
    </a>
</h5>

                        </div>
                    </div> <!--contactInfo-->
                    <div class="media contactInfo">
                        <div class="media-left">
                            <i class="fas fa-phone"></i>
                        </div>
                        <div class="media-body">
                            <h5 class="heading">need to call us?</h5>
                            <p>From Monday to Friday,10:00 AM - 8:00 PM, call us at:</p>
                           <h5>
    <a href="tel:9352693280">
        9352693280
    </a>
</h5>

                        </div>
                    </div> <!--contactInfo-->
                    <div class="media contactInfo">
                        <div class="media-left">
                            <i class="fas fa-question"></i>
                        </div>
                        <div class="media-body">
                            <h5 class="heading">we have great support</h5>
                            <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure. We provide the best Quality of products to you.</p>
                        </div>
                    </div> <!--contactInfo-->
                </div>
            </div>
        </div>
    </section>
      <section id="googleMapRow" class="row">
       <iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3605.830196112865!2d74.63440469999999!3d25.343478399999995!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3968c24a80b74741%3A0x69412c7d99f6204c!2sB.L.Soni%20College%20-%20Website%20Designing%20%26%20Development%20%7C%20Digtial%20Marketing%20%7C%20Data%20Science%20AI-ML%20Training!5e0!3m2!1sen!2sin!4v1770978747664!5m2!1sen!2sin" width="100%" height="450" style="border:0;" allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
    </section>
    
</asp:Content>

