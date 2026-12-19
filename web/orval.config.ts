import { defineConfig } from "orval";

export default defineConfig({
  api: {
    // Written by every `dotnet build` of the API
    input: { target: "../api/Api/Api.json" },
    output: {
      // One folder per controller (OpenAPI tag)
      mode: "tags-split",
      target: "lib/api/__generated__/endpoints.ts",
      schemas: "lib/api/__generated__/model",
      client: "fetch",
      // Read when the app runs, not when the code is generated
      baseUrl: { runtime: "process.env.API_URL" },
    },
  },
});
