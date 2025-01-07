import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChatboxtabComponent } from './chatboxtab.component';

describe('ChatboxtabComponent', () => {
  let component: ChatboxtabComponent;
  let fixture: ComponentFixture<ChatboxtabComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChatboxtabComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ChatboxtabComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
