use Purrleo;
-- -------------------------------------------------------------------
-- 04.04.21_InsertPurrMails_GER.sql								    --
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Mails (GER)!												--
-- -------------------------------------------------------------------

-- PROMPT Insert Profile Created Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'PRO_CREATED'),
	(select LanId from PurrLanguages where LanCode = 'GER'),
    'Dein Purrleo Profil!',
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
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hallo {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    Willkommen bei Purrleo! Wir freuen uns, dich an Bord zu haben, und freuen uns darauf, dir erstklassige Dienstleistungen anzubieten.
							    Um loszulegen, verifiziere bitte deine mit dem Konto verknüpfte E-Mail-Adresse, indem du auf den unten stehenden Link klickst.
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
                               Konto Verifizieren
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Wenn du Fragen hast oder Hilfe benötigst, wende dich gerne an unser Support-Team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
							    Viele Grüße,
                                <br>
                                Das Purrleo-Team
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
	(select LanId from PurrLanguages where LanCode = 'GER'),
    'Dein Purrleo Profil!',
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
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hallo {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    Wir bestätigen die Löschung deines Purrleo-Kontos, hoffen jedoch, dich irgendwann wiederzusehen!
							    <br>
							    Wenn du Anregungen zu unseren Dienstleistungen hast, die dir nicht gefallen haben, kontaktiere uns bitte, um es uns mitzuteilen!
							    <br>
							    Wenn du dein Profil versehentlich gelöscht hast, kannst du es innerhalb einer Woche wiederherstellen. In diesem Fall klicke bitte auf den unten stehenden Link oder kontaktiere unser Support-Team.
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
                               Konto Wiederherstellen
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Wenn du Fragen hast oder Hilfe benötigst, wende dich gerne an unser Support-Team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
							    Viele Grüße,
                                <br>
                                Das Purrleo-Team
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
	(select LanId from PurrLanguages where LanCode = 'GER'),
    'Dein Purrleo Profil!',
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
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hallo {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    Wir haben deine Anfrage erhalten, das Passwort deines Purrleo-Kontos zurückzusetzen. Durch Klicken auf den unten stehenden Link kannst du ein neues Passwort festlegen.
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
                               Passwort Zurücksetzen
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Wenn du Fragen hast oder Hilfe benötigst, wende dich gerne an unser Support-Team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
							    Viele Grüße,
                                <br>
                                Das Purrleo-Team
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
-- PROMPT Insert Email Changed Mail
insert into PurrMails (MaiLmDate, MaiEDate, MaiMtyId, MaiLanId, MaiSubject, MaiBody)
values (
	current_timestamp(),
    MaxDate(),
	(select MtyId from PurrMailTypes where MtyKey = 'EMAIL_CHANGED'),
	(select LanId from PurrLanguages where LanCode = 'GER'),
    'Dein Purrleo Profil!',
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
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">Hallo {Item!ProName2}!</p>
                            <p style=" color: #000000; font-family: ''Source Sans 3'', Arial, sans-serif; font-size: 24px;">
							    Wir haben deine Anfrage erhalten, die E-Mail-Adresse deines Purrleo-Kontos zu ändern.
							    Verifiziere diese E-Mail-Adresse, indem du auf den unten stehenden Link klickst.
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
                               E-Mail verifizieren
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding:20px 20px;">
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
                                Wenn du Fragen hast oder Hilfe benötigst, wende dich gerne an unser Support-Team.
                            </p>
                            <p style="color:#000000;font-family:''Source Sans 3'',Arial,sans-serif;font-size:24px">
							    Viele Grüße,
                                <br>
                                Das Purrleo-Team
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