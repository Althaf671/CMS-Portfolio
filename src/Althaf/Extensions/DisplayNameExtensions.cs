/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Althaf.Web.Attributes;

namespace Althaf.Web.Extensions;

internal static class DisplayNameExtensions
{
    public static string GetDisplayName(
        this PropertyInfo property,
        bool isAdmin)
    {
        if (isAdmin && property.IsDefined(typeof(ExcludeDisplayNameFromPublicAttribute), true))
        {
            return property.Name;
        }

        return property.GetCustomAttribute<DisplayAttribute>()?.GetName()
            ?? property.Name;
    }
}