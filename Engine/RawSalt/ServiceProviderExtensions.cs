using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace RawSalt;

public static class ServiceProviderExtensions
{
	public static T GetConfig<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>
		(this ServiceProvider provider) where T : class, new()
	{
		return provider.GetService<IOptions<T>>()?.Value ?? new T();
	}
}