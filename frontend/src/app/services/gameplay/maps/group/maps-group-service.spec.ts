import { TestBed } from '@angular/core/testing';

import { MapGroupService } from './maps-group-service';

describe('MapGroupService', () => {
  let service: MapGroupService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MapGroupService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
