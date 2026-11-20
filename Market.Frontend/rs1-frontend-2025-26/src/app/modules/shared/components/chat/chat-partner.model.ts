/** The other person of an open conversation. Every id in the chat is a USER id. */
export interface ChatPartner {
  userId: number;
  fullName: string;
  profileImageUrl?: string | null;
  role: string;
  /** Unread messages from this person when the conversation was opened (the thread also checks the history). */
  unreadCount: number;
}

/** True while the user can see the chat: the tab is visible and the window has focus. */
export function isChatFocused(): boolean {
  return document.visibilityState === 'visible' && document.hasFocus();
}
