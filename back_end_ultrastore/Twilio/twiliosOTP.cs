using Microsoft.Extensions.ObjectPool;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Interfaces;
using Twilio;
using Twilio.Rest.Verify.V2.Service;
public class TwilioOTP
{

    private readonly TwilioSettings _twilioSettings;

    public TwilioOTP(IOptions<TwilioSettings> options)
    {
        _twilioSettings = options.Value;

        TwilioClient.Init(_twilioSettings.AccountSID, _twilioSettings.AuthToken);
    }

    public async Task<bool> SendOtpAsync(string phoneUser)
    {
        try
        {
            var result = await Twilio.Rest.Verify.V2.Service.VerificationResource.CreateAsync(
                to: phoneUser,
                channel: "sms",
                pathServiceSid: _twilioSettings.VerifyServiceSid
            );
            Console.WriteLine("IS true talw");

            return result.Status == "pending";
        }
        catch (Twilio.Exceptions.ApiException ex)
        {
                        Console.WriteLine("ex fal talw:" + ex.Message);

            Console.WriteLine("IS false talw");

            return false;
        }
    }
    public async Task<bool> checkcodeinput(string OTPenter, string phoneUser)
    {

        var verificationCheck = await Twilio.Rest.Verify.V2.Service.VerificationCheckResource.CreateAsync(
        to: phoneUser,
        code: OTPenter,
        pathServiceSid: _twilioSettings.VerifyServiceSid
        );

        if (verificationCheck.Status == "approved" && verificationCheck.Valid.GetValueOrDefault())
        {
            Console.WriteLine("succe");
            return true;
        }
        else
        {
            return false;
        }


    }


}