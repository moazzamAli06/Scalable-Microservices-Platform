import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { NetworkUser } from '@lib/interfaces';


@Injectable({
  providedIn: 'root'
})
export class MessagingService {

  private users: NetworkUser[] = [
    {
      id: '1',
      name: 'Albert White',
      imageUrl: 'https://storage.googleapis.com/a1aa/image/bkGOFtNUzfwVRacaDfliX78jTJj1PY5E0zlbjz7fKDAfdC7PB.jpg',
      lastMessage: 'The investment landscape can be extremely dynamic...',
      messages: [
        { sender: 'Albert White', content: 'Hello!', timestamp: new Date() },
        { sender: 'Me', content: 'Hi Albert!', timestamp: new Date() },
      ],
    },
    {
      id: '2',
      name: 'John Cena',
      imageUrl: 'https://storage.googleapis.com/a1aa/image/bkGOFtNUzfwVRacaDfliX78jTJj1PY5E0zlbjz7fKDAfdC7PB.jpg',
      lastMessage: 'The investment landscape can be extremely dynamic...',
      messages: [
        { sender: 'Albert White', content: 'Hello!', timestamp: new Date() },
        { sender: 'Me', content: 'Hi Albert!', timestamp: new Date() },
      ],
    },
    {
      id: '3',
      name: 'Emma Watson',
      imageUrl: 'https://storage.googleapis.com/a1aa/image/bkGOFtNUzfwVRacaDfliX78jTJj1PY5E0zlbjz7fKDAfdC7PB.jpg',
      lastMessage: 'The investment landscape can be extremely dynamic...',
      messages: [
        { sender: 'Albert White', content: 'Hello!', timestamp: new Date() },
        { sender: 'Me', content: 'Hi Albert!', timestamp: new Date() },
      ],
    },
    {
      id: '4',
      name: 'Maria Latin',
      imageUrl: 'https://storage.googleapis.com/a1aa/image/bkGOFtNUzfwVRacaDfliX78jTJj1PY5E0zlbjz7fKDAfdC7PB.jpg',
      lastMessage: 'The investment landscape can be extremely dynamic...',
      messages: [
        { sender: 'Albert White', content: 'Hello!', timestamp: new Date() },
        { sender: 'Me', content: 'Hi Albert!', timestamp: new Date() },
      ],
    },

  ];

  private activeUser = new BehaviorSubject<NetworkUser | null>(null);

  getUsers() {
    return this.users;
  }

  setActiveUser(user: NetworkUser) {
    this.activeUser.next(user);
  }

  setChatWindowState(){
    this.activeUser.next(null);
  }

  getActiveUser() {
    return this.activeUser.asObservable();
  }
}
