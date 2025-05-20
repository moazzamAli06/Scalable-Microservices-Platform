import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdvisorChatboxComponent } from './advisor-chatbox.component';

describe('AdvisorChatboxComponent', () => {
  let component: AdvisorChatboxComponent;
  let fixture: ComponentFixture<AdvisorChatboxComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdvisorChatboxComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AdvisorChatboxComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
