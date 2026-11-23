using WpfVisualTreeMcp.Shared.Ipc;

namespace WpfVisualTreeMcp.Server.Services;

public partial class NamedPipeBridge
{
    public Task<InspectionIdentityResponse> GetInspectionIdentityAsync() => SendRequestAsync<InspectionIdentityRequest, InspectionIdentityResponse>(
        EnsureConnected().ProcessId, new InspectionIdentityRequest());

    public async Task<ClrReadResponse> ReadClrAsync(string elementHandle, string path, string[] fields, int skip, int take, string? generation, bool membersOnly = false, ClrReadMode mode = ClrReadMode.Auto)
    {
        var response = await SendRequestAsync<ClrReadRequest, ClrReadResponse>(EnsureConnected().ProcessId,
            new ClrReadRequest { ElementHandle = elementHandle, Path = path, Fields = fields, Skip = skip, Take = take, Generation = generation, MembersOnly = membersOnly, Mode = mode });
        if (!response.Success) throw ResponseError(response, "Inspector request failed");
        return response;
    }
}
