import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Allow external images if needed
  images: {
    remotePatterns: [],
  },
  
  // Rewrites can be used as a proxy to handle CORS during development
  // This forwards /api/* requests to the backend server
  async rewrites() {
    return [
      {
        source: '/api/:path*',
        destination: 'http://192.168.1.2:5049/api/:path*',
      },
    ];
  },
};

export default nextConfig;
