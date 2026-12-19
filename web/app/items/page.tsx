import Link from "next/link";
import { Suspense } from "react";

import { Container } from "@/components/container/container";
import { getApiItems } from "@/lib/api/__generated__/items/items";

async function ItemList() {
  const response = await getApiItems();

  return (
    <ul>
      {response.data.map((item) => (
        <li key={item.name}>{item.name}</li>
      ))}
    </ul>
  );
}

export default function ItemsPage() {
  return (
    <main>
      <Container>
        <h1>Items</h1>
        <Link href="/items/new">Add item</Link>
        <Suspense fallback={<p>Loading…</p>}>
          <ItemList />
        </Suspense>
      </Container>
    </main>
  );
}
