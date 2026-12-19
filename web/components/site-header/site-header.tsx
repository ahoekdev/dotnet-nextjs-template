import Link from "next/link";

import { Container } from "@/components/container/container";

import { SiteNav } from "./site-nav";
import styles from "./site-header.module.css";

export function SiteHeader() {
  return (
    <header>
      <Container>
        <div className={styles.inner}>
          <Link href="/">Home</Link>
          <SiteNav />
        </div>
      </Container>
    </header>
  );
}
