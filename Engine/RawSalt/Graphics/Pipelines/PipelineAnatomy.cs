using System.Collections.Immutable;

namespace RawSalt.Graphics.Pipelines;

// TODO; locked by AssetsLoader
// Pass "resource key" instead of source itself, 'cause we want provide raw code instead of slang
//
// Also want to create shader cache on platforms like Android, so maybe provide source code SHA-1 for lookup?
//
// Remove compiler from anatomy, and create it in backend itself

// TODO: RawSaltPrecompileShaders project property
// <RawSaltPrecompileShaders>SPIR-V;HLSL</RawSaltPrecompileShaders>
// Will save SPIR-V and HLSL intermediate shader code, instead of .slang source code

/// <summary>
/// Shader sources and the compiler that turns them into a pipeline interface.
/// </summary>
public sealed record PipelineAnatomy(SlangCompiler Compiler, params ImmutableArray<string> Sources);
