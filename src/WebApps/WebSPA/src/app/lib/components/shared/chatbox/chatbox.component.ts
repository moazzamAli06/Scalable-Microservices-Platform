import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  NgZone,
  OnDestroy,
  OnInit,
  Output,
  ViewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConnectedUser, Message, MessageGroup, NetworkItem } from '@lib/interfaces';
import { ChatService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import moment from 'moment';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { distinctUntilChanged, map, switchMap, takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-chatbox',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './chatbox.component.html',
  styleUrls: ['./chatbox.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatboxComponent implements OnInit, OnDestroy, AfterViewInit {
  isContentOverflowing = false;
  @Input() classList: string = '';
  @Input() parentClasses: string = '';
  @Input() advisorChat: boolean = false;
  @Input() activeUser: ConnectedUser | NetworkItem | null = null;
  @Input() set connectedUserId(value: string) {
    if (value) {
      this.connectedUserIdSubject.next(value);
    }
  }
  currentUserId: string = storage.getUserId();
  @Input() isCollapsed: boolean = true;
  newMessage: string = '';
  @Output() newMessageChange = new EventEmitter<string>();
  @Output() sendMessage = new EventEmitter<string>();
  @Output() onScrollUp = new EventEmitter<Event>();
  private destroy$ = new Subject<void>();
  chat$: Observable<MessageGroup[]>;
  isLoading$: Observable<boolean>;
  scrollToBottom$: Observable<void>;
  newMessageCleared$: Observable<void>;
  private connectedUserIdSubject = new BehaviorSubject<string>('');

  @ViewChild('contentContainer', { static: false }) contentContainer!: ElementRef;

  constructor(private chatService: ChatService, private cdr: ChangeDetectorRef, private ngZone: NgZone, private translate: TranslateService) {
    this.chat$ = this.connectedUserIdSubject.pipe(
      distinctUntilChanged(),
      switchMap(connectedUserId => {
        return this.chatService.getChat$(connectedUserId).pipe(map(messages => this.groupMessagesByDate(messages)));
      }),
    );

    this.isLoading$ = this.connectedUserIdSubject.pipe(
      distinctUntilChanged(),
      switchMap(connectedUserId => {
        if (!connectedUserId) {
          return new Observable<boolean>(observer => observer.next(false));
        }
        return this.chatService.getIsLoading$(connectedUserId);
      }),
    );

    this.scrollToBottom$ = this.connectedUserIdSubject.pipe(
      distinctUntilChanged(),
      switchMap(connectedUserId => {
        if (!connectedUserId) {
          return new Observable<never>();
        }
        return this.chatService.getScrollToBottom$(connectedUserId);
      }),
    );

    this.newMessageCleared$ = this.connectedUserIdSubject.pipe(
      distinctUntilChanged(),
      switchMap(connectedUserId => {
        if (!connectedUserId) {
          return new Observable<never>();
        }
        return this.chatService.getNewMessageCleared$(connectedUserId);
      }),
    );
  }

  ngOnInit(): void {
    // this.connectedUserIdSubject
    //   .pipe(
    //     distinctUntilChanged(),
    //     switchMap(connectedUserId => {
    //       if (!connectedUserId) {
    //         return new Observable<never>();
    //       }
    //       return this.chatService.getChat$(connectedUserId);
    //     }),
    //     takeUntil(this.destroy$),
    //   )
    //   .subscribe(messages => {
    //     if (messages) {
    //       this.cdr.detectChanges();
    //     }
    //     // if (!this.isCollapsed) {
    //     //   // Scroll when getScrollToBottom$ emits
    //     //   this.ngZone.runOutsideAngular(() => {
    //     //     setTimeout(() => {
    //     //     console.log(`Scrolling to bottom for connectedUserId: ${connectedUserId}`);
    //     //     this.scrollToBottom();
    //     //     this.cdr.detectChanges();
    //     //     }, 0);
    //     //   });
    //     // }
    //     // Clear input when getNewMessageCleared$ emits
    //     // if (clear) {
    //     // console.log(`Clearing input for connectedUserId: ${connectedUserId}`);
    //     // this.newMessageChange.emit('');
    //     // this.cdr.detectChanges();
    //     // }
    //     // Update chat when messages change
    //   });

    this.scrollToBottom$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      if (this.isCollapsed) {
        return;
      }
      this.ngZone.runOutsideAngular(() => {
        setTimeout(() => {
          this.scrollToBottom();
          this.cdr.detectChanges();
        });
      });
    });

    this.newMessageCleared$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.newMessage = '';
      this.newMessageChange.emit('');
      this.cdr.detectChanges();
    });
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
        label = this.translate.instant('common.today');
      } else if (moment(date).isSame(yesterday, 'day')) {
        label = this.translate.instant('common.yesterday');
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

  onSend(): void {
    if (this.newMessage.trim()) {
      this.sendMessage.emit(this.newMessage);
    }
  }

  onScroll(event: Event): void {
    this.onScrollUp.emit(event);
  }

  ngAfterViewInit(): void {
    this.checkContentOverflow();
  }

  checkContentOverflow(): void {
    const contentElement = this.contentContainer?.nativeElement;
    this.isContentOverflowing = contentElement?.scrollHeight > contentElement?.clientHeight;
  }

  scrollToBottom(): void {
    if (this.contentContainer && !this.isCollapsed) {
      const contentElement = this.contentContainer.nativeElement;
      contentElement.scrollTop = contentElement.scrollHeight;
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.chatService.destroy();
  }
}
