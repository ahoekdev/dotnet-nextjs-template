import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Web",
  description: "Template",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="en">
      <body>
        <div className="root">{children}</div>
      </body>
    </html>
  );
}
