import Link from "next/link";
import { Suspense } from "react";

import { Container } from "@/components/container/container";
import { getApiItems } from "@/lib/api/__generated__/items/items";

import styles from "./page.module.css";

interface ItemsPageProps {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}

async function ItemList({ searchParams }: ItemsPageProps) {
  const { after } = await searchParams;
  const response = await getApiItems({
    after: typeof after === "string" ? after : undefined,
    limit: 2,
  });

  if (response.status !== 200) {
    return <p>Could not load items.</p>;
  }

  const { items, nextCursor } = response.data;

  return (
    <>
      <ul>
        {items.map((item) => (
          <li key={item.id}>{item.name}</li>
        ))}
      </ul>
      <nav className={styles.nav}>
        {after !== undefined && <Link href="/items">First page</Link>}
        {nextCursor && <Link href={`/items?after=${nextCursor}`}>Next</Link>}
      </nav>
    </>
  );
}

export default function ItemsPage({ searchParams }: ItemsPageProps) {
  return (
    <main>
      <Container>
        <h1>Items</h1>
        <Link href="/items/new">Add item</Link>
        <Suspense fallback={<p>Loading…</p>}>
          <ItemList searchParams={searchParams} />
        </Suspense>
      </Container>
    </main>
  );
}
