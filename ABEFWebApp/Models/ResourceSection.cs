using System.ComponentModel.DataAnnotations;

namespace ABEFWebApp.Models;

public enum ResourceSection
{
    [Display(Name = "Your Copy of ABEF")]
    YourCopyOfAbef,

    [Display(Name = "How to Apply ABEF")]
    HowToApply,

    [Display(Name = "BPIR")]
    Bpir,

    [Display(Name = "Webinars")]
    Webinars,

    [Display(Name = "Documents")]
    Documents,

    [Display(Name = "Education")]
    Education,

    [Display(Name = "Case Studies")]
    CaseStudies,

    [Display(Name = "Tools")]
    Tools
}
