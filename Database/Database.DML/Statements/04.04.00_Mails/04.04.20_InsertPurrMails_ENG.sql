use Purrleo;
-- -------------------------------------------------------------------
-- 04.04.20_InsertPurrMails_ENG.sql								    --
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Mails (ENG)!												--
-- -------------------------------------------------------------------

-- PROMPT Insert Profile Created Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'PRO_CREATED'),
	(select LanId from PurrLanguages where LanCode = 'ENG'),
	'Your Purrleo Profile!',
	'<![CDATA[
    <body style=" margin: 0">
        <div style="background-color: #232323; margin: 0">
            <table cellpadding="0" cellspacing="0"
                   style="
                   align-items: center;
                   background-color: #ffffff;
                   border: none;
                   display: block;
                   margin: 0 auto;
                   width: 600px;">
                <tbody>
                    <tr>
                        <td style="padding: 0; margin: 0;">
                            <img src="https://www.purrleo.com/get-resource?file=logo%2Flight%2Flower&type=png" style=" height:50px; margin: 10px 14px" />
                        </td>
                    </tr>
                    <tr>
                        <td style=" padding: 20px 20px;">
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hello {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    Welcome to Purrleo! We''re thrilled to have you on board and look forward to providing you with top-notch services.
							    To get started, please verify your email address associated with the account by clicking the link below.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 20px">
                            <a href="https://www.purrleo.com/profile/verify-profile-email?actionkey={Item!ActionKey}"
                               style="
                               background: #2d2d2d;
                               border-radius: 24px;
                               color: #ffffff;
                               display: inline-block;
                               font-family: ''Source Sans 3'',Arial,sans-serif;
                               font-size: 20px;
                               padding: 10px 20px;
                               text-align: center;
                               text-decoration: none;
                               width: auto;">
                               Verify Account
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                If you have any questions or need assistance, feel free to reach out to our support team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Cheers,
                                <br>
                                The Purrleo Team
                            </p>
                        </td>
                    </tr>
				    <tr>
					    <td align="center">
						    <div>
							    <p style="color:#000000;display:inline-block;font-family:''Source Sans 3'',Arial,sans-serif;font-size:16px;text-align:center">
								    <a href="https://www.purrleo.com" style="color:#000000">&copy; 2023 Purrleo</a> |
								    <a href="https://www.purrleo.com/terms-and-conditions" style="color:#000000">Terms & Conditions</a> |
								    <a href="https://www.purrleo.com/privacy-policy" style="color:#000000">Privacy Policy</a> |
								    <a href="mailto:contact@purrleo.com" style="color:#000000">Contact</a> |
								    <a href="mailto:support@purrleo.com" style="color:#000000">Support</a>
							    </p>
						    </div>
					    </td>
				    </tr>
                </tbody>
            </table>
        </div>
    </body>
    ]]>'
);
-- PROMPT Insert Profile Deleted Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'PRO_DELETED'),
	(select LanId from PurrLanguages where LanCode = 'ENG'),
	'Your Purrleo Profile!',
	'<![CDATA[
    <body style=" margin: 0">
        <div style="background-color: #232323; margin: 0">
            <table cellpadding="0" cellspacing="0"
                   style="
                   align-items: center;
                   background-color: #ffffff;
                   border: none;
                   display: block;
                   margin: 0 auto;
                   width: 600px;">
                <tbody>
                    <tr>
                        <td style="padding: 0; margin: 0;">
                            <img src="https://www.purrleo.com/get-resource?file=logo%2Flight%2Flower&type=png" style=" height:50px; margin: 10px 14px" />
                        </td>
                    </tr>
                    <tr>
                        <td style=" padding: 20px 20px;">
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hello {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
                                We confirm the deletion of your purrleo account, but we hope to see you back eventually!
							    <br>
							    If you have any suggestions about our services that you found dissatisfying please contact us to let us know!
							    <br>
							    If you mistakenly deleted your profile you can still restore it for a week, in that case please click
							    the link below or contact our support team.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 20px">
                            <a href="https://www.purrleo.com/profile/restore-profile?actionkey={Item!ActionKey}"
                               style="
                               background: #2d2d2d;
                               border-radius: 24px;
                               color: #ffffff;
                               display: inline-block;
                               font-family: ''Source Sans 3'',Arial,sans-serif;
                               font-size: 20px;
                               padding: 10px 20px;
                               text-align: center;
                               text-decoration: none;
                               width: auto;">
                               Restore Account
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                If you have any questions or need assistance, feel free to reach out to our support team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Cheers,
                                <br>
                                The Purrleo Team
                            </p>
                        </td>
                    </tr>
				    <tr>
					    <td align="center">
						    <div>
							    <p style="color:#000000;display:inline-block;font-family:''Source Sans 3'',Arial,sans-serif;font-size:16px;text-align:center">
								    <a href="https://www.purrleo.com" style="color:#000000">&copy; 2023 Purrleo</a> |
								    <a href="https://www.purrleo.com/terms-and-conditions" style="color:#000000">Terms & Conditions</a> |
								    <a href="https://www.purrleo.com/privacy-policy" style="color:#000000">Privacy Policy</a> |
								    <a href="mailto:contact@purrleo.com" style="color:#000000">Contact</a> |
								    <a href="mailto:support@purrleo.com" style="color:#000000">Support</a>
							    </p>
						    </div>
					    </td>
				    </tr>
                </tbody>
            </table>
        </div>
    </body>
    ]]>'
);
-- PROMPT Insert Password Reset Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'PASSWORD_RESET'),
	(select LanId from PurrLanguages where LanCode = 'ENG'),
	'Your Purrleo Profile!',
	'<![CDATA[
    <body style=" margin: 0">
        <div style="background-color: #232323; margin: 0">
            <table cellpadding="0" cellspacing="0"
                   style="
                   align-items: center;
                   background-color: #ffffff;
                   border: none;
                   display: block;
                   margin: 0 auto;
                   width: 600px;">
                <tbody>
                    <tr>
                        <td style="padding: 0; margin: 0;">
                            <img src="https://www.purrleo.com/get-resource?file=logo%2Flight%2Flower&type=png" style=" height:50px; margin: 10px 14px" />
                        </td>
                    </tr>
                    <tr>
                        <td style=" padding: 20px 20px;">
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hello {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    We have received your request to reset the password of your purrleo account. By clicking the link below, you will be able to set a new password.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 20px">
                            <a href="https://www.purrleo.com/get-form?form=submit-reset-profile-password&version={Item!Version}&actionkey={Item!ActionKey}"
                               style="
                               background: #2d2d2d;
                               border-radius: 24px;
                               color: #ffffff;
                               display: inline-block;
                               font-family: ''Source Sans 3'',Arial,sans-serif;
                               font-size: 20px;
                               padding: 10px 20px;
                               text-align: center;
                               text-decoration: none;
                               width: auto;">
                               Reset Password
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                If you have any questions or need assistance, feel free to reach out to our support team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Cheers,
                                <br>
                                The Purrleo Team
                            </p>
                        </td>
                    </tr>
				    <tr>
					    <td align="center">
						    <div>
							    <p style="color:#000000;display:inline-block;font-family:''Source Sans 3'',Arial,sans-serif;font-size:16px;text-align:center">
								    <a href="https://www.purrleo.com" style="color:#000000">&copy; 2023 Purrleo</a> |
								    <a href="https://www.purrleo.com/policy/terms-and-conditions" style="color:#000000">Terms & Conditions</a> |
								    <a href="https://www.purrleo.com/policy/privacy-policy" style="color:#000000">Privacy Policy</a> |
								    <a href="mailto:contact@purrleo.com" style="color:#000000">Contact</a> |
								    <a href="mailto:support@purrleo.com" style="color:#000000">Support</a>
							    </p>
						    </div>
					    </td>
				    </tr>
                </tbody>
            </table>
        </div>
    </body>
    ]]>'
);
-- PROMPT Insert Email Changed Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'EMAIL_CHANGED'),
	(select LanId from PurrLanguages where LanCode = 'ENG'),
	'Your Purrleo Profile!',
	'<![CDATA[
    <body style=" margin: 0">
        <div style="background-color: #232323; margin: 0">
            <table cellpadding="0" cellspacing="0"
                   style="
                   align-items: center;
                   background-color: #ffffff;
                   border: none;
                   display: block;
                   margin: 0 auto;
                   width: 600px;">
                <tbody>
                    <tr>
                        <td style="padding: 0; margin: 0;">
                            <img src="https://www.purrleo.com/get-resource?file=logo%2Flight%2Flower&type=png" style=" height:50px; margin: 10px 14px" />
                        </td>
                    </tr>
                    <tr>
                        <td style=" padding: 20px 20px;">
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hello {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
                                We have received your request to change the email of your Purrleo account.
                                Verify this email address by clicking the link below.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 20px">
                            <a href=" https://www.purrleo.com/profile/verify-profile-email?actionkey={Item!ActionKey}"
                               style="
                               background: #2d2d2d;
                               border-radius: 24px;
                               color: #ffffff;
                               display: inline-block;
                               font-family: ''Source Sans 3'',Arial,sans-serif;
                               font-size: 20px;
                               padding: 10px 20px;
                               text-align: center;
                               text-decoration: none;
                               width: auto;">
                               Verify Email
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                If you have any questions or need assistance, feel free to reach out to our support team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Cheers,
                                <br>
                                The Purrleo Team
                            </p>
                        </td>
                    </tr>
				    <tr>
					    <td align="center">
						    <div>
							    <p style="color:#000000;display:inline-block;font-family:''Source Sans 3'',Arial,sans-serif;font-size:16px;text-align:center">
								    <a href="https://www.purrleo.com" style="color:#000000">&copy; 2023 Purrleo</a> |
								    <a href="https://www.purrleo.com/policy/terms-and-conditions" style="color:#000000">Terms & Conditions</a> |
								    <a href="https://www.purrleo.com/policy/privacy-policy" style="color:#000000">Privacy Policy</a> |
								    <a href="mailto:contact@purrleo.com" style="color:#000000">Contact</a> |
								    <a href="mailto:support@purrleo.com" style="color:#000000">Support</a>
							    </p>
						    </div>
					    </td>
				    </tr>
                </tbody>
            </table>
        </div>
    </body>
    ]]>'
);