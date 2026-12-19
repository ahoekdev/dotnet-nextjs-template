"use server";

import { redirect } from "next/navigation";

import { postApiItems } from "@/lib/api/__generated__/items/items";

export interface AddItemState {
  name: string;
  error?: string;
}

export async function addItem(
  _state: AddItemState,
  formData: FormData,
): Promise<AddItemState> {
  const name = String(formData.get("name") ?? "");

  const response = await postApiItems({ name });

  if (response.status === 400) {
    return {
      name,
      error:
        Object.values(response.data.errors ?? {}).flat()[0] ?? "Invalid item.",
    };
  }

  if (response.status !== 201) {
    return { name, error: "Could not add the item. Try again." };
  }

  redirect("/items");
}
