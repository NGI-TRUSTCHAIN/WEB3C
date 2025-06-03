using Microsoft.Extensions.DependencyInjection;
using WB3C.BridgeChain;
using WB3C.BridgeChain.AlgorandChain;
using WB3C.BridgeChain.Ipfs;
using WB3C.BridgeChain.Nethereum;

namespace WB3C.AlgorandChain
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBridgeChain(this IServiceCollection services)
        {
            return services
                .AddScoped<WB3CAlgorandService>()
                .AddScoped<INFTKernel, NFTKernelNethereum>()
                .AddScoped<IpfsManager>()
            ;
        }

    }
}
