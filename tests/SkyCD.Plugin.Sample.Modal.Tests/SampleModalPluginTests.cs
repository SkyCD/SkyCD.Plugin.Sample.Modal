using SkyCD.SDK.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Modal;
using System.Reflection;
using SkyCD.SDK.Attributes;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.Sample.Modal.Tests;

public sealed class SampleModalPluginTests
{
    [Fact]
    public void AssemblyDeclaresModalCapability()
    {
        var pluginId = typeof(SampleModalPlugin).Assembly.GetCustomAttribute<PluginIdAttribute>();

        Assert.Equal("SkyCD.Plugin.Sample.Modal", pluginId?.Id);
        Assert.True(typeof(IModalPluginCapability).IsAssignableFrom(typeof(SampleModalPlugin)));
        Assert.Single(typeof(SampleModalPlugin).GetConstructors());
    }

    [Fact]
    public void DeclaresExportPermissionsAndPayloadContracts()
    {
        var descriptor = new SampleModalPlugin().Modal;

        Assert.Equal("sample.modal.confirm-export", descriptor.ModalId);
        Assert.Equal(new[] { "catalog.read", "catalog.export" }, descriptor.RequiredPermissions);
        Assert.Equal(new ModalPayloadContract("sample.modal.confirm-export.input", IsRequired: true), descriptor.InputContract);
        Assert.Equal(new ModalPayloadContract("sample.modal.confirm-export.output", IsRequired: true), descriptor.OutputContract);
    }

    [Fact]
    public async Task OpenReturnsConfirmationPayload()
    {
        var plugin = new SampleModalPlugin();
        var result = await plugin.OpenModalAsync(new ModalOpenRequest
        {
            ModalId = "sample.modal.confirm-export",
            Input = new ModalPayload("sample.modal.confirm-export.input", new Dictionary<string, object?>
            {
                ["selectedCount"] = 3
            }),
            GrantedPermissions = ["catalog.read", "catalog.export"]
        });

        Assert.True(result.Success, result.Error);
        Assert.Equal("sample.modal.confirm-export.output", result.Output!.TypeId);
        var payload = Assert.IsType<Dictionary<string, object?>>(result.Output.Value);
        Assert.True(Assert.IsType<bool>(payload["confirmed"]));
        Assert.Equal(DateTimeKind.Utc, Assert.IsType<DateTime>(payload["timestampUtc"]).Kind);
    }

    [Fact]
    public async Task OpenRejectsUnknownModal()
    {
        var result = await new SampleModalPlugin().OpenModalAsync(new ModalOpenRequest
        {
            ModalId = "sample.modal.unknown"
        });

        Assert.False(result.Success);
        Assert.Contains("Unsupported modal", result.Error);
    }

    [Fact]
    public async Task UnsupportedRequestUsesThePluginCatalogAndKeepsTheId()
    {
        const string id = "sample.unknown";
        var translations = new LithuanianTranslations();
        var plugin = new SampleModalPlugin(translations);
        var result = await plugin.OpenModalAsync(new ModalOpenRequest { ModalId = id });

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(translations.Catalog);
        Assert.Contains("unsupported_modal:", catalog.GetCatalog("en"));
        Assert.Contains("unsupported_modal:", catalog.GetCatalog("lt"));
        Assert.False(result.Success);
        Assert.Equal($"Nepalaikomas dialogas „{id}“.", result.Error);
    }

    private sealed class LithuanianTranslations : ITranslationService
    {
        public EmbeddedTranslationCatalog? Catalog { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Catalog = catalog;

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();

        public IReadOnlyDictionary<string, string> GetTranslations() => new Dictionary<string, string>();

        public string Format(string key, params object[] arguments) => key == "errors.unsupported_modal"
            ? $"Nepalaikomas dialogas „{arguments[0]}“."
            : key;
    }
}
