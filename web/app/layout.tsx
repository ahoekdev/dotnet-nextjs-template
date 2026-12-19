import type { Metadata } from "next";

import { SiteHeader } from "@/components/site-header/site-header";

import "./globals.css";

export const metadata: Metadata = {
  title: "Web",
  description: "Template",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="en">
      <body>
        <div className="root">
          <SiteHeader />
          {children}
        </div>
      </body>
    </html>
  );
}
