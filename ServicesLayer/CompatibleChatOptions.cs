// Copyright (c) Thanh Duy-Steve Author (@thanhduykx) - original contributions. https://github.com/thanhduykx
namespace ServicesLayer;

public sealed record CompatibleChatOptions(
    bool Enabled,
    string ApiKey,
    string Model,
    int TimeoutSeconds,
    string BaseUrl);
