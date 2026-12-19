import { Container } from "@/components/container/container";

import { AddItemForm } from "./add-item-form";

export default function AddItemPage() {
  return (
    <main>
      <Container>
        <h1>Add item</h1>
        <AddItemForm />
      </Container>
    </main>
  );
}
