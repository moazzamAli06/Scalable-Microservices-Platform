import {
  Component,
  Input,
  Output,
  EventEmitter,
  ViewChild,
  ElementRef,
  OnInit,
  ChangeDetectionStrategy,
  AfterViewInit,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import moment from 'moment';
import { ConnectedUser, Message, MessageGroup, NetworkItem } from '@lib/interfaces';

@Component({
  selector: 'app-chatbox',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chatbox.component.html',
  styleUrls: ['./chatbox.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatboxComponent implements OnInit, AfterViewInit {
  isContentOverflowing = false;
  @Input() classList: string = '';
  @Input() parentClasses: string = '';
  @Input() advisorChat: boolean = false;
  @Input() activeUser: ConnectedUser | NetworkItem | null = null;
  @Input() currentUserId: string = '';
  @Input() set chatSubject(value: BehaviorSubject<Message[]> | undefined) {
    this._chatSubject = value || new BehaviorSubject<Message[]>([]);
    this.chat$ = this._chatSubject.asObservable().pipe(map(this.groupMessagesByDate));
  }
  @Input() isCollapsed: boolean = true;
  @Input() newMessage: string = '';
  @Input() isLoading: boolean = false;
  @Output() sendMessage = new EventEmitter<string>();
  @Output() onScrollUp = new EventEmitter<Event>();
  @ViewChild('contentContainer', { static: false }) contentContainer!: ElementRef;

  private _chatSubject: BehaviorSubject<Message[]> = new BehaviorSubject<Message[]>([]);
  chat$: Observable<MessageGroup[]> = this._chatSubject.asObservable().pipe(map(this.groupMessagesByDate));

  ngOnInit(): void {
    // Optional: Log for debugging if needed
    if (!this._chatSubject) {
      console.warn('chatSubject is not initialized');
    }
  }

  private groupMessagesByDate(messages: Message[]): MessageGroup[] {
    const grouped = messages.reduce((acc: { [key: string]: Message[] }, message) => {
      const date = moment(message.createdAt).startOf('day').format('YYYY-MM-DD');
      if (!acc[date]) {
        acc[date] = [];
      }
      acc[date].push(message);
      return acc;
    }, {});

    return Object.keys(grouped).map(date => {
      let label;
      const today = moment().startOf('day');
      const yesterday = moment().subtract(1, 'days').startOf('day');

      if (moment(date).isSame(today, 'day')) {
        label = 'Today';
      } else if (moment(date).isSame(yesterday, 'day')) {
        label = 'Yesterday';
      } else {
        label = moment(date).format('DD MMM YYYY');
      }

      return {
        date,
        label,
        messages: grouped[date],
      };
    });
  }

  ngAfterViewInit(): void {
    this.checkContentOverflow();
  }

  checkContentOverflow(): void {
    const contentElement = this.contentContainer?.nativeElement;
    this.isContentOverflowing = contentElement?.scrollHeight > contentElement?.clientHeight;
  }

  onSend(): void {
    this.sendMessage.emit(this.newMessage);
  }

  onScroll(event: Event): void {
    this.onScrollUp.emit(event);
  }

  scrollToBottom(): void {
    if (this.contentContainer) {
      const contentElement = this.contentContainer.nativeElement;
      contentElement.scrollTop = contentElement.scrollHeight;
    }
  }
}
