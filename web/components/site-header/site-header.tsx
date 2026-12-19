import Link from "next/link";

import { SiteNav } from "./site-nav";
import styles from "./site-header.module.css";

export function SiteHeader() {
  return (
    <header className={styles.header}>
      <Link href="/">Home</Link>
      <SiteNav />
    </header>
  );
}
