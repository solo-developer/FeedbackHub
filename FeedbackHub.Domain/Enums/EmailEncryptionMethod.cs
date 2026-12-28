using System.ComponentModel.DataAnnotations;

namespace FeedbackHub.Domain.Enums
{
    public enum EmailEncryptionMethod
    {
        [Display(Name = "None (not secure)")]
        None,
        /// <summary>Encrypted from the start.</summary>
        [Display(Name = "SSL/TLS (usually port 465)")]
        SSL,
        /// <summary>Starts without encryption and then switches to it. Nothing is sent when the server cannot.</summary>
        [Display(Name = "STARTTLS (usually port 587)")]
        TLS
    }
}
