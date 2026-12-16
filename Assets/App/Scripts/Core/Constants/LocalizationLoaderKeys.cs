using System;
using App.Scripts.Core.Enums;

namespace App.Scripts.Core.Constants
{
    public static class LocalizationLoaderKeys
    {
        public const string BOOT_TITLE = "LOADER_BOOT_TITLE";
        public const string BOOT_DESCRIPTION = "LOADER_BOOT_DESCRIPTION";

        public static string Title(LoaderMoment moment)
        {
            return moment switch
            {
                LoaderMoment.Boot => BOOT_TITLE,
                _ => throw new ArgumentOutOfRangeException(nameof(moment), moment, null)
            };
        }

        public static string Description(LoaderMoment moment)
        {
            return moment switch
            {
                LoaderMoment.Boot => BOOT_DESCRIPTION,
                _ => throw new ArgumentOutOfRangeException(nameof(moment), moment, null)
            };
        }
    }
}
